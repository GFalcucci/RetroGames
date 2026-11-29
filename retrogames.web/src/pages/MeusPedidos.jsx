import { useEffect, useState } from 'react'
import { Link } from 'react-router-dom'
import { pedidoApi } from '../api/servicos'
import {
  formatarPreco,
  formatarDataHora
} from '../lib/formato'
import {
  MensagemErro,
  EstadoVazio
} from '../components/MensagensEstado'

export default function MeusPedidos() {
  const [pedidos, setPedidos] = useState([])
  const [carregando, setCarregando] = useState(true)
  const [erro, setErro] = useState('')
  const [tentativa, setTentativa] = useState(0)

  useEffect(() => {
    let ativo = true

    async function carregar() {
      setCarregando(true)
      setErro('')

      try {
        const dados = await pedidoApi.listarMeus()

        if (ativo) {
          setPedidos(dados)
        }
      } catch (falha) {
        if (ativo) {
          setErro(
            falha.response?.data?.errorMessage ||
            'Não foi possível carregar seus pedidos.'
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
  }, [tentativa])

  return (
    <section className="container py-4">
      <h1 className="mb-4">Meus pedidos</h1>

      {carregando ? (
        <p role="status">Carregando seus pedidos...</p>
      ) : erro ? (
        <MensagemErro
          mensagem={erro}
          aoTentarNovamente={() => setTentativa(t => t + 1)}
        />
      ) : pedidos.length === 0 ? (
        <EstadoVazio titulo="Você ainda não tem pedidos.">
          <p>Explore o catálogo para escolher seu próximo jogo.</p>
          <Link to="/" className="btn btn-primary">
            Ir ao catálogo
          </Link>
        </EstadoVazio>
      ) : (
        pedidos.map(pedido => (
          <article className="card mb-4" key={pedido.id}>
            <div className="card-body">
              <div className="d-flex flex-wrap justify-content-between gap-2">
                <h2 className="h5">Pedido #{pedido.id}</h2>
                <Link
  to={`/pedidos/${pedido.id}`}
  className="btn btn-outline-primary btn-sm"
>
  Ver detalhes
</Link>
                <span className="badge text-bg-secondary align-self-start">
                  {pedido.situacao}
                </span>
              </div>

              <p className="text-muted">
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
                      <th scope="col">Preço pago por unidade</th>
                      <th scope="col">Subtotal</th>
                    </tr>
                  </thead>
                  <tbody>
                    {pedido.itens.map(item => (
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

              <p className="text-end fw-bold mb-0">
                Total: {formatarPreco(pedido.total)}
              </p>
            </div>
          </article>
        ))
      )}
    </section>
  )
}