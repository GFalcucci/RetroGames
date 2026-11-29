import { useEffect, useState } from 'react'
import { generoApi } from '../../api/servicos'
import {
  obterMensagemErro,
  obterErrosDosCampos
} from '../../api/erros'
import {
  Carregando,
  MensagemErro,
  EstadoVazio
} from '../../components/MensagensEstado'

const formularioInicial = {
  nome: ''
}

function Generos() {
  const [generos, setGeneros] = useState([])
  const [carregando, setCarregando] = useState(true)
  const [erro, setErro] = useState(null)

  const [formulario, setFormulario] = useState(formularioInicial)
  const [idEmEdicao, setIdEmEdicao] = useState(null)
  const [formularioVisivel, setFormularioVisivel] = useState(false)
  const [salvando, setSalvando] = useState(false)

  const [erroFormulario, setErroFormulario] = useState(null)
  const [errosCampos, setErrosCampos] = useState({})
  const [erroExclusao, setErroExclusao] = useState(null)
  const [mensagemSucesso, setMensagemSucesso] = useState(null)

  async function carregarGeneros() {
    setCarregando(true)
    setErro(null)

    try {
      const dados = await generoApi.listar()
      setGeneros(dados ?? [])
    } catch (erro) {
      setErro(obterMensagemErro(erro))
    } finally {
      setCarregando(false)
    }
  }

  useEffect(() => {
    carregarGeneros()
  }, [])

  function limparFormulario() {
    setFormulario(formularioInicial)
    setIdEmEdicao(null)
    setFormularioVisivel(false)
    setErroFormulario(null)
    setErrosCampos({})
  }

  function iniciarNovoCadastro() {
    setFormulario(formularioInicial)
    setIdEmEdicao(null)
    setErroFormulario(null)
    setErrosCampos({})
    setErroExclusao(null)
    setMensagemSucesso(null)
    setFormularioVisivel(true)
  }

  function iniciarEdicao(genero) {
    setFormulario({ nome: genero.nome })
    setIdEmEdicao(genero.id)
    setErroFormulario(null)
    setErrosCampos({})
    setErroExclusao(null)
    setMensagemSucesso(null)
    setFormularioVisivel(true)
  }

  function atualizarCampo(evento) {
    const { name, value } = evento.target

    setFormulario((anterior) => ({
      ...anterior,
      [name]: value
    }))

    setErrosCampos((anterior) => ({
      ...anterior,
      [name]: undefined
    }))
  }

  async function salvarGenero(evento) {
    evento.preventDefault()

    setSalvando(true)
    setErroFormulario(null)
    setErrosCampos({})

    const dados = { nome: formulario.nome }

    try {
      if (idEmEdicao !== null) {
        await generoApi.alterar(idEmEdicao, dados)
        setMensagemSucesso('Gênero alterado com sucesso.')
      } else {
        await generoApi.inserir(dados)
        setMensagemSucesso('Gênero cadastrado com sucesso.')
      }

      limparFormulario()
      await carregarGeneros()
    } catch (erro) {
      setErroFormulario(obterMensagemErro(erro))
      setErrosCampos(obterErrosDosCampos(erro))
    } finally {
      setSalvando(false)
    }
  }

  async function excluirGenero(genero) {
    const confirmar = window.confirm(
      `Tem certeza que deseja excluir o gênero "${genero.nome}"?`
    )

    if (!confirmar) return

    setErroExclusao(null)
    setMensagemSucesso(null)

    try {
      await generoApi.excluir(genero.id)
      setMensagemSucesso('Gênero excluído com sucesso.')
      await carregarGeneros()
    } catch (erro) {
      setErroExclusao(obterMensagemErro(erro))
    }
  }

  return (
    <div>
      <div className="d-flex justify-content-between align-items-center mb-4">
        <h1>Administração de gêneros</h1>

        <button
          type="button"
          className="btn btn-primary"
          onClick={iniciarNovoCadastro}
        >
          Novo gênero
        </button>
      </div>

      {mensagemSucesso && (
        <div className="alert alert-success" role="status">
          {mensagemSucesso}
        </div>
      )}

      {erroExclusao && (
        <div className="alert alert-danger" role="alert">
          {erroExclusao}
        </div>
      )}

      {formularioVisivel && (
        <div className="card mb-4">
          <div className="card-body">
            <h2 className="h5 mb-3">
              {idEmEdicao !== null ? 'Editar gênero' : 'Novo gênero'}
            </h2>

            {erroFormulario && (
              <div className="alert alert-danger" role="alert">
                {erroFormulario}
              </div>
            )}

            <form onSubmit={salvarGenero}>
              <div className="mb-3">
                <label htmlFor="nome" className="form-label">
                  Nome
                </label>

                <input
                  type="text"
                  id="nome"
                  name="nome"
                  maxLength={80}
                  autoFocus
                  className={`form-control ${errosCampos.nome ? 'is-invalid' : ''}`}
                  value={formulario.nome}
                  onChange={atualizarCampo}
                />

                {errosCampos.nome && (
                  <div className="invalid-feedback">
                    {errosCampos.nome.join(' ')}
                  </div>
                )}
              </div>

              <button
                type="submit"
                className="btn btn-success me-2"
                disabled={salvando}
              >
                {salvando ? 'Salvando...' : 'Salvar'}
              </button>

              <button
                type="button"
                className="btn btn-secondary"
                onClick={limparFormulario}
                disabled={salvando}
              >
                Cancelar
              </button>
            </form>
          </div>
        </div>
      )}

      {carregando && <Carregando mensagem="Carregando gêneros..." />}

      {!carregando && erro && (
        <MensagemErro mensagem={erro} aoTentarNovamente={carregarGeneros} />
      )}

      {!carregando && !erro && generos.length === 0 && (
        <EstadoVazio titulo="Nenhum gênero cadastrado." />
      )}

      {!carregando && !erro && generos.length > 0 && (
        <div className="table-responsive">
          <table className="table table-striped table-hover">
            <thead>
              <tr>
                <th>ID</th>
                <th>Nome</th>
                <th>Ações</th>
              </tr>
            </thead>

            <tbody>
              {generos.map((genero) => (
                <tr key={genero.id}>
                  <td>{genero.id}</td>
                  <td>{genero.nome}</td>
                  <td>
                    <button
                      type="button"
                      className="btn btn-outline-primary btn-sm"
                      aria-label={`Editar o gênero ${genero.nome}`}
                      onClick={() => iniciarEdicao(genero)}
                    >
                      Editar
                    </button>

                    <button
                      type="button"
                      className="btn btn-outline-danger btn-sm ms-2"
                      aria-label={`Excluir o gênero ${genero.nome}`}
                      onClick={() => excluirGenero(genero)}
                    >
                      Excluir
                    </button>
                  </td>
                </tr>
              ))}
            </tbody>
          </table>
        </div>
      )}
    </div>
  )
}

export default Generos