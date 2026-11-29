import { useEffect, useState } from 'react'
import { pedidoApi, situacaoPedidoApi } from '../../api/servicos'
import { obterMensagemErro } from '../../api/erros'
import { formatarPreco, formatarDataHora } from '../../lib/formato'
import {
  Carregando,
  MensagemErro,
  EstadoVazio
} from '../../components/MensagensEstado'

function classeSituacao(descricao) {
  switch (descricao) {
    case 'Pendente':
      return 'text-bg-warning'
    case 'Pago':
      return 'text-bg-success'
    case 'Enviado':
      return 'text-bg-primary'
    case 'Cancelado':
      return 'text-bg-danger'
    default:
      return 'text-bg-secondary'
  }
}

function Pedidos() {
  const [situacoes, setSituacoes] = useState([])
  const [erroSituacoes, setErroSituacoes] = useState(null)

  const [pedidos, setPedidos] = useState([])
  const [filtro, setFiltro] = useState('')
  const [carregando, setCarregando] = useState(true)
  const [erro, setErro] = useState(null)
  const [tentativa, setTentativa] = useState(0)

  const [escolhas, setEscolhas] = useState({})
  const [salvandoId, setSalvandoId] = useState(null)
  const [erroAlteracao, setErroAlteracao] = useState(null)
  const [mensagemSucesso, setMensagemSucesso] = useState(null)

  // As situações carregam uma vez só.
  useEffect(() => {
    situacaoPedidoApi
      .listar()
      .then((dados) => setSituacoes(dados ?? []))
      .catch((falha) => setErroSituacoes(obterMensagemErro(falha)))
  }, [])

  // Os pedidos recarregam quando o filtro muda ou depois de salvar uma situação.
  useEffect(() => {
    let ativo = true

    setCarregando(true)
    setErro(null)

    pedidoApi
      .listarTodos(filtro)
      .then((dados) => {
        if (ativo) {
          setPedidos(dados ?? [])
          setEscolhas({})
        }
      })
      .catch((falha) => {
        if (ativo) setErro(obterMensagemErro(falha))
      })
      .finally(() => {
        if (ativo) setCarregando(false)
      })

    return () => {
      ativo = false
    }
  }, [filtro, tentativa])

  // O pedido traz só a descrição da situação; o id vem da lista de situações.
  function idDaSituacaoAtual(pedido) {
    return String(
      situacoes.find((situacao) => situacao.descricao === pedido.situacao)?.id ?? ''
    )
  }

  function situacaoEscolhida(pedido) {
    return escolhas[pedido.id] ?? idDaSituacaoAtual(pedido)
  }

  function escolherSituacao(idPedido, valor) {
    setEscolhas((anterior) => ({ ...anterior, [idPedido]: valor }))
  }

  function mudarFiltro(evento) {
    setMensagemSucesso(null)
    setErroAlteracao(null)
    setFiltro(evento.target.value)
  }

  async function alterarSituacao(pedido) {
    setSalvandoId(pedido.id)
    setErroAlteracao(null)
    setMensagemSucesso(null)

    try {
      const atualizado = await pedidoApi.alterarSituacao(
        pedido.id,
        Number(situacaoEscolhida(pedido))
      )

      setMensagemSucesso(
        `Situação do pedido #${pedido.id} alterada para ${atualizado.situacao}.`
      )
      setTentativa((valor) => valor + 1)
    } catch (falha) {
      setErroAlteracao(obterMensagemErro(falha))
    } finally {
      setSalvandoId(null)
    }
  }

  return (
    <section>
      <h1 className="mb-4">Administração de pedidos</h1>

      <div className="row g-2 mb-4">
        <div className="col-12 col-md-4">
          <label htmlFor="filtro-situacao" className="form-label">
            Filtrar por situação
          </label>
          <select
            id="filtro-situacao"
            className="form-select"
            value={filtro}
            onChange={mudarFiltro}
          >
            <option value="">Todas as situações</option>
            {situacoes.map((situacao) => (
              <option key={situacao.id} value={situacao.id}>
                {situacao.descricao}
              </option>
            ))}
          </select>
        </div>
      </div>

      {erroSituacoes && (
        <div className="alert alert-danger" role="alert">
          {erroSituacoes}
        </div>
      )}

      {mensagemSucesso && (
        <div className="alert alert-success" role="status">
          {mensagemSucesso}
        </div>
      )}

      {erroAlteracao && (
        <div className="alert alert-danger" role="alert">
          {erroAlteracao}
        </div>
      )}

      {carregando && <Carregando mensagem="Carregando pedidos..." />}

      {!carregando && erro && (
        <MensagemErro
          mensagem={erro}
          aoTentarNovamente={() => setTentativa((valor) => valor + 1)}
        />
      )}

      {!carregando && !erro && pedidos.length === 0 && (
        <EstadoVazio titulo="Nenhum pedido encontrado.">
          {filtro && <p>Não há pedidos com a situação escolhida.</p>}
        </EstadoVazio>
      )}

      {!carregando && !erro && pedidos.length > 0 && (
        <>
          <p className="text-muted">{pedidos.length} pedido(s)</p>

          {pedidos.map((pedido) => {
            const semMudanca =
              situacaoEscolhida(pedido) === idDaSituacaoAtual(pedido)

            return (
              <article className="card mb-4" key={pedido.id}>
                <div className="card-body">
                  <div className="d-flex flex-wrap justify-content-between align-items-center gap-2">
                    <h2 className="h5 mb-0">Pedido #{pedido.id}</h2>
                    <span className={`badge ${classeSituacao(pedido.situacao)}`}>
                      {pedido.situacao}
                    </span>
                  </div>

                  <p className="text-muted mt-2">
                    {formatarDataHora(pedido.dataPedido)}
                  </p>

                  <div className="table-responsive">
                    <table className="table align-middle">
                      <caption className="visually-hidden">
                        Itens do pedido {pedido.id}
                      </caption>
                      <thead>
                        <tr>
                          <th scope="col">Jogo</th>
                          <th scope="col">Quantidade</th>
                          <th scope="col">Preço por unidade</th>
                          <th scope="col">Subtotal</th>
                        </tr>
                      </thead>
                      <tbody>
                        {pedido.itens.map((item) => (
                          <tr key={item.idJogo}>
                            <td>{item.nomeJogo}</td>
                            <td>{item.quantidade}</td>
                            <td>{formatarPreco(item.precoUnitario)}</td>
                            <td>{formatarPreco(item.subtotal)}</td>
                          </tr>
                        ))}
                      </tbody>
                    </table>
                  </div>

                  <p className="text-end fw-bold">
                    Total: {formatarPreco(pedido.total)}
                  </p>

                  <div className="row g-2 align-items-end">
                    <div className="col-12 col-sm-6 col-md-4">
                      <label
                        htmlFor={`situacao-${pedido.id}`}
                        className="form-label"
                      >
                        Nova situação do pedido #{pedido.id}
                      </label>
                      <select
                        id={`situacao-${pedido.id}`}
                        className="form-select"
                        value={situacaoEscolhida(pedido)}
                        onChange={(evento) =>
                          escolherSituacao(pedido.id, evento.target.value)
                        }
                        disabled={salvandoId === pedido.id}
                      >
                        {situacoes.map((situacao) => (
                          <option key={situacao.id} value={situacao.id}>
                            {situacao.descricao}
                          </option>
                        ))}
                      </select>
                    </div>

                    <div className="col-12 col-sm-6 col-md-4">
                      <button
                        type="button"
                        className="btn btn-primary"
                        onClick={() => alterarSituacao(pedido)}
                        disabled={semMudanca || salvandoId === pedido.id}
                      >
                        {salvandoId === pedido.id
                          ? 'Salvando...'
                          : 'Alterar situação'}
                      </button>
                    </div>
                  </div>
                </div>
              </article>
            )
          })}
        </>
      )}
    </section>
  )
}

export default Pedidos