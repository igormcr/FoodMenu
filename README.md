# FoodMenu — RandomMenuProject

Aplicação web em **ASP.NET Core Razor Pages (.NET 8)** para gerar e exibir menus aleatórios de refeições.

## Descrição

- Gera e exibe menus aleatórios em páginas Razor
- Organizada em `Models`, `ViewModels`, `Services` e `Pages`
- Containerizada com Docker (build multi-stage .NET 8) e configurada para deploy no Railway (`railway.toml`)

## Stack

- .NET 8 / ASP.NET Core Razor Pages
- Docker
- Railway

## Executando localmente

```bash
dotnet restore
dotnet build
dotnet run --project RandomMenuProject
```

## Executando com Docker

```bash
docker build -t foodmenu .
docker run -p 8080:80 foodmenu
```

## Estrutura

- `RandomMenuProject/Pages` — páginas Razor (`Index.cshtml`, `Index.cshtml.cs`, ...)
- `RandomMenuProject/Models`, `ViewModels`, `Services` — modelos, view models e lógica de geração dos menus
- `RandomMenuProject/wwwroot` — arquivos estáticos (CSS, JS, imagens)
- `Dockerfile` / `railway.toml` — build e deploy
- `RandomMenuProject.sln` — solução
