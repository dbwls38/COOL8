# Stage 1: Build
FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

COPY ["McpServer1/McpServer1.csproj", "McpServer1/"]
RUN dotnet restore "McpServer1/McpServer1.csproj"

COPY . .
RUN dotnet build "McpServer1/McpServer1.csproj" -c Release -o /app/build

# Stage 2: Publish
FROM build AS publish
RUN dotnet publish "McpServer1/McpServer1.csproj" -c Release -o /app/publish /p:UseAppHost=false

# Stage 3: Runtime
FROM mcr.microsoft.com/dotnet/aspnet:10.0
WORKDIR /app
COPY --from=publish /app/publish .

# Environment variables
ENV GEMINI_API_KEY=""
ENV OPENAI_API_KEY=""

# Health check
HEALTHCHECK --interval=30s --timeout=3s --start-period=40s --retries=3 \
	CMD dotnet McpServer1.dll --test || exit 1

ENTRYPOINT ["dotnet", "McpServer1.dll"]
