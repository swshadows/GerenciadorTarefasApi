FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

RUN dotnet tool install --global dotnet-ef --version 10.*
ENV PATH="$PATH:/root/.dotnet/tools"

COPY ["GerenciadorTarefasApi/GerenciadorTarefasApi.csproj", "GerenciadorTarefasApi/"]
RUN dotnet restore "GerenciadorTarefasApi/GerenciadorTarefasApi.csproj"

COPY . .
WORKDIR "/src/GerenciadorTarefasApi"
RUN dotnet ef database update
RUN dotnet publish "GerenciadorTarefasApi.csproj" -c Release -o /app/publish /p:UseAppHost=false

FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS final
WORKDIR /app

ENV ASPNETCORE_ENVIRONMENT=Development
EXPOSE 8080

COPY --from=build /app/publish .
COPY --from=build /src/GerenciadorTarefasApi/tarefas.db .

ENTRYPOINT ["dotnet", "GerenciadorTarefasApi.dll"]
