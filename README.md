Création projet Web Api
dotnet new webapi -n MonNouveauProjet

Ajout au sln
dotnet sln add MonNouveauProjet/MonNouveauProjet.csproj

Installation des packages
dotnet add package Microsoft.EntityFrameworkCore
dotnet add package Microsoft.EntityFrameworkCore.SqlServer
dotnet add package Microsoft.EntityFrameworkCore.InMemory
dotnet add package Microsoft.EntityFrameworkCore.Tools

Outils de migration
dotnet tool install --global dotnet-ef

Génération de controller
dotnet add package Microsoft.VisualStudio.Web.CodeGeneration.Design
dotnet tool install --global dotnet-aspnet-codegenerator
dotnet aspnet-codegenerator --help
dotnet aspnet-codegenerator controller \
    -name NomController \
    -m ApiNetCore.Models.TodoItem \
    -dc ApiNetCore.Models.TodoContext \
    --useAsyncActions \
    --noViews \
    --force

Jwt Auth
dotnet add package Microsoft.AspNetCore.Authentication.JwtBearer
dotnet add package Microsoft.IdentityModel.Tokens --version 6.34.0
dotnet add package System.IdentityModel.Tokens.Jwt --version 7.0.3



