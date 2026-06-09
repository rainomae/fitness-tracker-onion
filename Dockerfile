FROM mcr.microsoft.com/dotnet/sdk:latest AS build
WORKDIR /app

# Copy project files for layer caching
COPY Base.Contracts/Base.Contracts.csproj Base.Contracts/
COPY Base.Domain/Base.Domain.csproj Base.Domain/
COPY Base.DAL/Base.DAL.csproj Base.DAL/
COPY Base.Helpers/Base.Helpers.csproj Base.Helpers/
COPY App.Domain/App.Domain.csproj App.Domain/
COPY App.Contracts.DAL/App.Contracts.DAL.csproj App.Contracts.DAL/
COPY App.Contracts.BLL/App.Contracts.BLL.csproj App.Contracts.BLL/
COPY App.DAL.EF/App.DAL.EF.csproj App.DAL.EF/
COPY App.DTO/App.DTO.csproj App.DTO/
COPY App.Resources/App.Resources.csproj App.Resources/
COPY App.BLL/App.BLL.csproj App.BLL/
COPY WebApp/WebApp.csproj WebApp/

RUN dotnet restore WebApp/WebApp.csproj

COPY . .
RUN dotnet publish WebApp/WebApp.csproj -c Release -o /app/publish --no-restore

FROM mcr.microsoft.com/dotnet/aspnet:latest AS runtime
WORKDIR /app
COPY --from=build /app/publish .
EXPOSE 8080
ENTRYPOINT ["dotnet", "WebApp.dll"]
