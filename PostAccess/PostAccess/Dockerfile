# See https://aka.ms/customizecontainer to learn how to customize your debug container and how Visual Studio uses this Dockerfile to build your images for faster debugging.

FROM mcr.microsoft.com/dotnet/runtime:8.0 AS base
WORKDIR /app

FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
ARG BUILD_CONFIGURATION=Release
WORKDIR /src

COPY ["./PostAccess/PostAccess/PostAccess.csproj", "PostAcces/"]

# Print the current working directory
RUN pwd
# List files in the current directory to verify the context
RUN ls -la /src


RUN dotnet restore "PostAcces/PostAccess.csproj"
WORKDIR "/src/PostAccess"
COPY . .

RUN dotnet build "./PostAccess/PostAccess/PostAccess.csproj" -c $BUILD_CONFIGURATION -o /app/build

FROM build AS publish
ARG BUILD_CONFIGURATION=Release
RUN dotnet publish "./PostAccess/PostAccess/PostAccess.csproj" -c $BUILD_CONFIGURATION -o /app/publish /p:UseAppHost=false

FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "PostAccess.dll"]
