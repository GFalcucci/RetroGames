# React + Vite

This template provides a minimal setup to get React working in Vite with HMR and some Oxlint rules.

Currently, two official plugins are available:

- [@vitejs/plugin-react](https://github.com/vitejs/vite-plugin-react/blob/main/packages/plugin-react) uses [Oxc](https://oxc.rs)
- [@vitejs/plugin-react-swc](https://github.com/vitejs/vite-plugin-react/blob/main/packages/plugin-react-swc) uses [SWC](https://swc.rs/)

## React Compiler

The React Compiler is not enabled on this template because of its impact on dev & build performances. To add it, see [this documentation](https://react.dev/learn/react-compiler/installation).

## Expanding the Oxlint configuration

If you are developing a production application, we recommend using TypeScript with type-aware lint rules enabled. Check out the [TS template](https://github.com/vitejs/vite/tree/main/packages/create-vite/template-react-ts) for information on how to integrate TypeScript and Oxlint's TypeScript related rules in your project.
## C05 — Meus pedidos

- Página: `/meus-pedidos`, com login obrigatório.
- API: `GET /api/Pedido/meus`.
- Lista somente os pedidos do usuário autenticado, do mais recente
  para o mais antigo.
- Exibe situação, data, total e itens com quantidade e preço pago.
- Inclui estados de carregamento, erro e lista vazia.
- Cada pedido possui um link para seus detalhes.

## C06 — Detalhes do pedido

- Página: `/pedidos/:id`, com login obrigatório.
- API: `GET /api/Pedido/{id}`.
- O dono pode consultar seu pedido; administradores podem consultar
  pedidos de qualquer usuário.
- Exibe situação, data, total e itens com os preços registrados na compra.
- Jogos inativos continuam aparecendo no histórico.
- Acesso de outro usuário: HTTP 403, código 113.
- Pedido inexistente: HTTP 404, código 109.
- Requisição sem autenticação: HTTP 401.

## Validação de C05 e C06

- Testes automatizados:
  `RetroGames.WebApi.UnitTests/Services/ConsultaPedidoServiceTests.cs`.
- Execução de `dotnet test`: 28 testes passaram, sem falhas.
- Compilação do frontend com `npm run build`: concluída com sucesso.
- Verificados manualmente: listagem, detalhes, navegação entre as páginas
  e respostas 401, 403 e 404.