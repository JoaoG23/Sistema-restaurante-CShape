# Sistema-restaurante-C-
Desenvolver um sistema para restaurante que permita gerenciar pedidos de  maneira eficiente.
dotnet --version

dotnet new webapi --use-controllers -o Sistema-Restaurante

dotnet add package Microsoft.EntityFrameworkCore --version 7.0.7

dotnet build

dotnet tool install --global dotnet-ef --version 7.0.0
dotnet ef --version
dotnet ef migrations add Inicial
dotnet ef database update

dotnet ef migrations list

4. Limpar e Reconstruir (Clean and Rebuild)
Após salvar o arquivo .csproj com as versões atualizadas, volte ao terminal e execute os seguintes comandos para garantir que o NuGet resolva os pacotes corretamente:

dotnet restore
dotnet clean
dotnet build


Como Voltar uma Versão (Downgrade)

dotnet ef database update 20251113175056_Inicial

dotnet ef database update 0