import { useCallback, useEffect, useState } from "react";
import "./DpMoveis.css";

const endpoint = "/api/DpMoveis";

export default function DpMoveis({ apiBaseUrl = "", token }) {
  const [registros, setRegistros] = useState([]);
  const [form, setForm] = useState(emptyForm);
  const [arquivo, setArquivo] = useState(null);
  const [carregando, setCarregando] = useState(true);
  const [salvando, setSalvando] = useState(false);
  const [erro, setErro] = useState("");
  const [mensagem, setMensagem] = useState("");

  const carregarRegistros = useCallback(async () => {
    setCarregando(true);
    setErro("");
    try {
      const response = await request(endpoint, {}, apiBaseUrl, token);
      if (!response.ok) throw new Error(await responseError(response));
      setRegistros(await response.json());
    } catch (error) {
      setErro(error.message);
    } finally {
      setCarregando(false);
    }
  }, [apiBaseUrl, token]);

  useEffect(() => {
    carregarRegistros();
  }, [carregarRegistros]);

  function atualizarCampo(event) {
    const { name, value } = event.target;
    setForm((atual) => ({ ...atual, [name]: value }));
  }

  function limparFormulario() {
    setForm(emptyForm());
    setArquivo(null);
    setMensagem("");
    setErro("");
    const inputArquivo = document.getElementById("dp-moveis-termo-pdf");
    if (inputArquivo) inputArquivo.value = "";
  }

  async function salvar(event) {
    event.preventDefault();
    setErro("");
    setMensagem("");
    setSalvando(true);

    try {
      let response;
      if (form.id) {
        response = await request(
          `${endpoint}/${form.id}`,
          {
            method: "PUT",
            headers: { "Content-Type": "application/json" },
            body: JSON.stringify({
              departamento: form.departamento,
              aparelho: form.aparelho,
              responsavel: form.responsavel,
              contato: form.contato || null,
              dataDoTermo: new Date(`${form.dataDoTermo}T00:00:00`).toISOString(),
            }),
          },
          apiBaseUrl,
          token,
        );
      } else {
        const body = new FormData();
        body.append("departamento", form.departamento);
        body.append("aparelho", form.aparelho);
        body.append("responsavel", form.responsavel);
        body.append("contato", form.contato);
        body.append("dataDoTermo", new Date(`${form.dataDoTermo}T00:00:00`).toISOString());
        if (arquivo) body.append("termoPdf", arquivo);

        response = await request(endpoint, { method: "POST", body }, apiBaseUrl, token);
      }

      if (!response.ok) throw new Error(await responseError(response));
      limparFormulario();
      setMensagem(form.id ? "Cadastro atualizado." : "Cadastro criado.");
      await carregarRegistros();
    } catch (error) {
      setErro(error.message);
    } finally {
      setSalvando(false);
    }
  }

  function editar(registro) {
    setForm({
      id: registro.id,
      departamento: registro.departamento ?? "",
      aparelho: registro.aparelho ?? "",
      responsavel: registro.responsavel ?? "",
      contato: registro.contato ?? "",
      dataDoTermo: registro.dataDoTermo ? registro.dataDoTermo.slice(0, 10) : "",
    });
    setArquivo(null);
    setErro("");
    setMensagem("");
    window.scrollTo({ top: 0, behavior: "smooth" });
  }

  async function excluir(registro) {
    if (!window.confirm(`Excluir o cadastro de ${registro.aparelho}?`)) return;
    setErro("");
    setMensagem("");
    try {
      const response = await request(`${endpoint}/${registro.id}`, { method: "DELETE" }, apiBaseUrl, token);
      if (!response.ok) throw new Error(await responseError(response));
      setMensagem("Cadastro excluído.");
      await carregarRegistros();
    } catch (error) {
      setErro(error.message);
    }
  }

  async function baixarTermo(registro) {
    setErro("");
    try {
      const response = await request(`${endpoint}/${registro.id}/termo`, {}, apiBaseUrl, token);
      if (!response.ok) throw new Error(await responseError(response));
      const url = URL.createObjectURL(await response.blob());
      const link = document.createElement("a");
      link.href = url;
      link.download = registro.nomeArquivoTermo || "termo.pdf";
      document.body.appendChild(link);
      link.click();
      link.remove();
      window.setTimeout(() => URL.revokeObjectURL(url), 1000);
    } catch (error) {
      setErro(error.message);
    }
  }

  return (
    <main className="dp-moveis">
      <header className="dp-moveis__header">
        <div>
          <h1>DP de móveis</h1>
          <p>Cadastre os equipamentos, responsáveis e termos de entrega.</p>
        </div>
        <button className="dp-moveis__button dp-moveis__button--secondary" type="button" onClick={carregarRegistros}>
          Atualizar lista
        </button>
      </header>

      {erro && <div className="dp-moveis__alert dp-moveis__alert--error" role="alert">{erro}</div>}
      {mensagem && <div className="dp-moveis__alert dp-moveis__alert--success" role="status">{mensagem}</div>}

      <form className="dp-moveis__form" onSubmit={salvar}>
        <h2>{form.id ? "Editar cadastro" : "Novo cadastro"}</h2>
        <div className="dp-moveis__fields">
          <label>
            Departamento
            <input name="departamento" value={form.departamento} onChange={atualizarCampo} maxLength={100} required />
          </label>
          <label>
            Aparelho
            <input name="aparelho" value={form.aparelho} onChange={atualizarCampo} maxLength={150} required />
          </label>
          <label>
            Responsável
            <input name="responsavel" value={form.responsavel} onChange={atualizarCampo} maxLength={100} required />
          </label>
          <label>
            Contato
            <input name="contato" value={form.contato} onChange={atualizarCampo} maxLength={150} placeholder="Telefone, ramal ou e-mail" />
          </label>
          <label>
            Data do termo
            <input name="dataDoTermo" type="date" value={form.dataDoTermo} onChange={atualizarCampo} required />
          </label>
          {!form.id && (
            <label>
              Termo em PDF
              <input
                id="dp-moveis-termo-pdf"
                type="file"
                accept="application/pdf,.pdf"
                onChange={(event) => setArquivo(event.target.files?.[0] ?? null)}
                required
              />
              <small>Arquivo PDF de até 10 MB.</small>
            </label>
          )}
        </div>
        <div className="dp-moveis__actions">
          <button className="dp-moveis__button" type="submit" disabled={salvando}>
            {salvando ? "Salvando..." : form.id ? "Salvar alterações" : "Cadastrar"}
          </button>
          {form.id && (
            <button className="dp-moveis__button dp-moveis__button--secondary" type="button" onClick={limparFormulario}>
              Cancelar edição
            </button>
          )}
        </div>
      </form>

      <section className="dp-moveis__list" aria-labelledby="dp-moveis-list-title">
        <h2 id="dp-moveis-list-title">Cadastros</h2>
        {carregando ? <p>Carregando cadastros...</p> : registros.length === 0 ? <p>Nenhum cadastro encontrado.</p> : (
          <div className="dp-moveis__table-wrap">
            <table>
              <thead>
                <tr>
                  <th>Departamento</th>
                  <th>Aparelho</th>
                  <th>Responsável</th>
                  <th>Contato</th>
                  <th>Data do termo</th>
                  <th>Termo</th>
                  <th>Ações</th>
                </tr>
              </thead>
              <tbody>
                {registros.map((registro) => (
                  <tr key={registro.id}>
                    <td>{registro.departamento}</td>
                    <td>{registro.aparelho}</td>
                    <td>{registro.responsavel}</td>
                    <td>{registro.contato || "—"}</td>
                    <td>{registro.dataDoTermo ? new Date(registro.dataDoTermo).toLocaleDateString() : "—"}</td>
                    <td>
                      {registro.possuiTermoPdf ? (
                        <button className="dp-moveis__link" type="button" onClick={() => baixarTermo(registro)}>
                          {registro.nomeArquivoTermo || "Baixar PDF"}
                        </button>
                      ) : "Sem PDF"}
                    </td>
                    <td className="dp-moveis__row-actions">
                      <button className="dp-moveis__link" type="button" onClick={() => editar(registro)}>Editar</button>
                      <button className="dp-moveis__link dp-moveis__link--danger" type="button" onClick={() => excluir(registro)}>Excluir</button>
                    </td>
                  </tr>
                ))}
              </tbody>
            </table>
          </div>
        )}
      </section>
    </main>
  );
}

function emptyForm() {
  return { id: null, departamento: "", aparelho: "", responsavel: "", contato: "", dataDoTermo: "" };
}

async function request(path, options, apiBaseUrl, token) {
  const authToken = token ?? (typeof window !== "undefined" ? window.localStorage.getItem("token") : null);
  const headers = new Headers(options.headers ?? {});
  if (authToken) headers.set("Authorization", `Bearer ${authToken}`);
  return fetch(`${apiBaseUrl}${path}`, { ...options, headers });
}

async function responseError(response) {
  const body = await response.text();
  if (body) {
    try {
      const parsed = JSON.parse(body);
      if (parsed.error) return parsed.error;
      if (parsed.title) return parsed.title;
    } catch {
      return body;
    }
  }
  return `A solicitação falhou (${response.status}).`;
}