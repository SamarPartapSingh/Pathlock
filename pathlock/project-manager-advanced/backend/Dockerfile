# .NET 8 SDK
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /app

# copy project
COPY ProjectManager.Advanced.Api.csproj ./
RUN dotnet restore

# copy rest and publish
COPY . .
RUN dotnet publish -c Release -o /out

# final stage: run
FROM mcr.microsoft.com/dotnet/aspnet:8.0
WORKDIR /app
COPY --from=build /out ./
ENV ASPNETCORE_URLS=http://0.0.0.0:8080
EXPOSE 8080
ENTRYPOINT ["dotnet", "ProjectManager.Advanced.Api.dll"]
