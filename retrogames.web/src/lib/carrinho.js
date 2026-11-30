export const QUANTIDADE_MINIMA = 1
export const QUANTIDADE_MAXIMA = 10

const CHAVE = 'retrogames.carrinho'

// Mantém a quantidade entre 1 e 10 (ou entre 1 e o teto informado).
// No carrinho o teto é sempre 10: o cliente pode escolher mais do que há
// em estoque e recebe o aviso de `avisoDoItem`, em vez de a tela corrigir
// o valor em silêncio.
export function limitarQuantidade(quantidade, teto = QUANTIDADE_MAXIMA) {
  const limite = Math.max(QUANTIDADE_MINIMA, Math.min(QUANTIDADE_MAXIMA, teto))
  const numero = Number(quantidade) || QUANTIDADE_MINIMA

  return Math.max(QUANTIDADE_MINIMA, Math.min(numero, limite))
}

// Devolve o aviso de erro de um item do carrinho, ou null se está tudo certo.
// O estoque guardado serve só para exibir: quem decide é a API (erro 111).
export function avisoDoItem(item) {
  if (item.indisponivel) {
    return 'Este jogo não está mais disponível para venda. Remova-o do carrinho.'
  }

  if (item.estoque <= 0) {
    return 'Este jogo está esgotado. Remova-o do carrinho.'
  }

  if (item.quantidade > item.estoque) {
    return `Só há ${item.estoque} em estoque e você escolheu ` +
      `${item.quantidade}. Reduza a quantidade para continuar.`
  }

  return null
}

// O carrinho fica só no navegador. Não é token de sessão (RS01).
// O que está aqui serve apenas para exibir: o preço cobrado vem do banco.
export function lerCarrinho() {
  try {
    const bruto = localStorage.getItem(CHAVE)
    const itens = bruto ? JSON.parse(bruto) : []

    if (!Array.isArray(itens)) {
      return []
    }

    return itens.filter(item =>
      Number.isInteger(item?.idJogo) &&
      Number.isInteger(item?.quantidade) &&
      typeof item?.nome === 'string' &&
      typeof item?.preco === 'number'
    )
  } catch {
    return []
  }
}

export function salvarCarrinho(itens) {
  try {
    localStorage.setItem(CHAVE, JSON.stringify(itens))
  } catch {
    // Sem armazenamento disponível: o carrinho vale só nesta visita.
  }
}
