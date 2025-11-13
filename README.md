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