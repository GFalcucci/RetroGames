import { useEffect, useState } from 'react'
import { Link, useParams } from 'react-router-dom'
import { pedidoApi } from '../api/servicos'
import { formatarPreco, formatarDataHora } from '../lib/formato'

export default function DetalhePedido() {
  const { id } = useParams()
  const [pedido, setPedido] = useState(null)
  const [carregando, setCarregando] = useState(true)
  const [erro, setErro] = useState('')
  const [tentativa, setTentativa] = useState(0)

  useEffect(() => {
    let ativo = true

    async function carregar() {
      setCarregando(true)
      setErro('')
      setPedido(null)

      try {
        const dados = await pedidoApi.buscarPorId(id)

        if (ativo) {
          setPedido(dados)
        }
      } catch (error) {
        if (ativo) {
          setErro(
            error.response?.data?.errorMessage ||
            'Não foi possível carregar o pedido.'
          )
        }
      } finally {
        if (ativo) {
          setCarregando(false)
        }
      }
    }

    carregar()

    return () => {
      ativo = false
    }
  }, [id, tentativa])

  return (
    <section className="container py-4">
      <Link to="/meus-pedidos" className="btn btn-outline-secondary mb-3">
        Voltar para meus pedidos
      </Link>

      <h1 className="mb-4">Detalhes do pedido</h1>

      {carregando && (
        <p role="status">Carregando pedido...</p>
      )}

      {!carregando && erro && (
        <div className="alert alert-danger" role="alert">
          <p>{erro}</p>
          <button
            type="button"
            className="btn btn-outline-danger"
            onClick={() => setTentativa(valor => valor + 1)}
          >
            Tentar novamente
          </button>
        </div>
      )}

      {!carregando && !erro && pedido && (
        <article className="card">
          <div className="card-body">
            <div className="d-flex flex-wrap justify-content-between align-items-center gap-2">
              <h2 className="h4 mb-0">Pedido #{pedido.id}</h2>
              <span className="badge bg-secondary">
                {pedido.situacao}
              </span>
            </div>

            <p className="text-muted mt-3">
              Data: {formatarDataHora(pedido.dataPedido)}
            </p>

            <div className="table-responsive">
              <table className="table">
                <caption className="visually-hidden">
                  Itens do pedido #{pedido.id}
                </caption>
                <thead>
                  <tr>
                    <th scope="col">Jogo</th>
                    <th scope="col">Quantidade</th>
                    <th scope="col">Preço pago por unidade</th>
                    <th scope="col">Subtotal</th>
                  </tr>
                </thead>
                <tbody>
                  {pedido.itens.map((item, indice) => (
                    <tr key={`${item.idJogo}-${indice}`}>
                      <td>{item.nomeJogo}</td>
                      <td>{item.quantidade}</td>
                      <td>{formatarPreco(item.precoUnitario)}</td>
                      <td>{formatarPreco(item.subtotal)}</td>
                    </tr>
                  ))}
                </tbody>
              </table>
            </div>

            <p className="text-end fw-bold fs-5 mb-0">
              Total: {formatarPreco(pedido.total)}
            </p>
          </div>
        </article>
      )}
    </section>
  )
}