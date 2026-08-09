# 06 — Tecnologias e Dependências

## Plataforma e linguagem

| Item | Versão / Detalhe |
|------|-----------------|
| Linguagem | C# |
| Runtime | .NET 8.0 (`net8.0`) |
| Tipo de projeto | Console Application (`<OutputType>Exe`) |
| IDE utilizada | Visual Studio 2022 (versão 17.9.34902.65, conforme o `.sln`) |
| Sistema operacional alvo | Windows (uso explícito de `Environment.SpecialFolder.Desktop`) |

---

## Configurações do projeto (`.csproj`)

```xml
<Project Sdk="Microsoft.NET.Sdk">
  <PropertyGroup>
    <OutputType>Exe</OutputType>
    <TargetFramework>net8.0</TargetFramework>
    <RootNamespace>Spider_Man_s_Rogues_Gallery</RootNamespace>
    <ImplicitUsings>enable</ImplicitUsings>
    <Nullable>enable</Nullable>
  </PropertyGroup>
</Project>
```

- **`ImplicitUsings`** habilitado: os namespaces comuns do .NET (`System`, `System.Collections.Generic`, etc.) são incluídos automaticamente.
- **`Nullable`** habilitado: o compilador verifica referências nulas — porém há vários lugares com supressão implícita (`!`) e propriedades `nullable` que podem gerar erros em runtime.

---

## Dependências NuGet

**Declaradas no `.csproj`:** Nenhuma.

**Presente no `bin/Debug/net8.0/`:** `Newtonsoft.Json.dll`

> ⚠️ **Inconsistência:** O arquivo `Newtonsoft.Json.dll` está na pasta de saída compilada, mas não há referência a esse pacote no `.csproj`. O código-fonte usa `System.Text.Json` (nativo do .NET), não `Newtonsoft.Json`. Provável resíduo de uma versão anterior do projeto em que o Newtonsoft era usado, sem que a DLL tenha sido removida do repositório (a pasta `bin/` não deveria estar no repositório, pois o `.gitignore` a exclui — mas ela foi commitada antes da regra ser aplicada, ou o `.gitignore` foi adicionado depois).

---

## Bibliotecas utilizadas (da SDK padrão do .NET)

| Biblioteca | Uso no projeto |
|-----------|---------------|
| `System.Text.Json` | Desserialização do `lista_vilao.json` via `JsonSerializer.Deserialize` e atributos `[JsonPropertyName]` |
| `System.IO` | `File.ReadAllText`, `File.ReadAllLines`, `File.AppendAllText`, `File.WriteAllText`, `File.Exists`, `Path.Combine` |
| `System` | `Console`, `Environment.GetFolderPath`, `StringComparison` |
| `System.Collections.Generic` | `List<T>` |
| `System.Linq` | Importado em alguns arquivos, mas não usado efetivamente no código ativo |
| `System.Globalization` | Importado em `PreencheListaVilao.cs` (código legado comentado), não utilizado no código ativo |

---

## Dependências externas em tempo de execução

O programa depende da existência dos seguintes recursos no ambiente do usuário:

| Recurso | Descrição | Consequência se ausente |
|---------|-----------|------------------------|
| `lista_vilao.json` (4 pastas acima do executável) | Catálogo de vilões | Exceção não tratada na inicialização — programa não inicia |
| Área de Trabalho do Windows | Diretório para o relatório `.txt` | Exceção ao tentar gerar ou ler o relatório |

---

## Controle de versão

| Item | Detalhe |
|------|---------|
| Sistema | Git |
| Hospedagem | GitHub (`ucl-julia-matheus`) |
| Branch principal | `main` |
| Último commit | `7df28b1` — mensagem: "FIM" |
| Número de commits visíveis | 5 (conforme histórico disponível) |
