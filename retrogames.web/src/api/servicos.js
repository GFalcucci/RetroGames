import api from './api'

export const autenticacaoApi = {
  async entrar(dados) {
    const resposta = await api.post('/Autenticacao/login', dados)
    return resposta.data.data
  },

  async sair() {
    const resposta = await api.post('/Autenticacao/logout')
    return resposta.data.data
  },

  async usuarioAtual() {
    const resposta = await api.get('/Autenticacao/eu')
    return resposta.data.data
  },

  async cadastrar(dados) {
    const resposta = await api.post('/Autenticacao/cadastrar', dados)
    return resposta.data.data
  }
}

export const pedidoApi = {
  async inserir(dados) {
    const resposta = await api.post('/Pedido', dados)
    return resposta.data.data
  },

  async listarMeus() {
    const resposta = await api.get('/Pedido/meus')
    return resposta.data.data
  },

  async buscarPorId(id) {
    const resposta = await api.get(`/Pedido/${id}`)
    return resposta.data.data
  },

  async listarTodos(idSituacao) {
    const resposta = await api.get('/Pedido', {
      params: idSituacao ? { idSituacao } : {}
    })
    return resposta.data.data
  },

  async alterarSituacao(id, idSituacao) {
    const resposta = await api.put(`/Pedido/${id}/situacao`, { idSituacao })
    return resposta.data.data
  }
}

export const situacaoPedidoApi = {
  async listar() {
    const resposta = await api.get('/SituacaoPedido')
    return resposta.data.data
  }
}

export const plataformaApi = {
  async listar() {
    const resposta = await api.get('/Plataforma')
    return resposta.data.data
  },

  async obterPorId(id) {
    const resposta = await api.get(`/Plataforma/${id}`)
    return resposta.data.data
  },

  async inserir(dados) {
    const resposta = await api.post('/Plataforma', dados)
    return resposta.data.data
  },

  async alterar(id, dados) {
    const resposta = await api.put(`/Plataforma/${id}`, dados)
    return resposta.data.data
  },

  async excluir(id) {
    const resposta = await api.delete(`/Plataforma/${id}`)
    return resposta.data.data
  }
}

export const generoApi = {
  async listar() {
    const resposta = await api.get('/Genero')
    return resposta.data.data
  },

  async obterPorId(id) {
    const resposta = await api.get(`/Genero/${id}`)
    return resposta.data.data
  },

  async inserir(dados) {
    const resposta = await api.post('/Genero', dados)
    return resposta.data.data
  },

  async alterar(id, dados) {
    const resposta = await api.put(`/Genero/${id}`, dados)
    return resposta.data.data
  },

  async excluir(id) {
    const resposta = await api.delete(`/Genero/${id}`)
    return resposta.data.data
  }
}

export const condicaoJogoApi = {
  async listar() {
    const resposta = await api.get('/tabelatipo/condicoes-jogo')
    return resposta.data.data
  }
}

export const jogoApi = {
  async listar(parametros = {}) {
    const resposta = await api.get('/Jogo', {
      params: parametros
    })
    return resposta.data.data
  },

  async buscarPorId(id) {
    const resposta = await api.get(`/Jogo/${id}`)
    return resposta.data.data
  },

  async inserir(dados) {
    const resposta = await api.post('/Jogo', dados)
    return resposta.data.data
  },

  async alterar(id, dados) {
    const resposta = await api.put(`/Jogo/${id}`, dados)
    return resposta.data.data
  },

  async excluir(id) {
    const resposta = await api.delete(`/Jogo/${id}`)
    return resposta.data.data
  },

  async ativar(id) {
    const resposta = await api.put(`/Jogo/${id}/ativar`)
    return resposta.data.data
  }
}