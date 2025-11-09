# Build stage
FROM mcr.microsoft.com/dotnet/sdk:9.0 AS build
WORKDIR /src

# Copy solution and project files
COPY ["CourseService/CourseService.Api/CourseService.Api.csproj", "CourseService/CourseService.Api/"]
COPY ["CourseService/CourseService.Application/CourseService.Application.csproj", "CourseService/CourseService.Application/"]
COPY ["CourseService/CourseService.Domain/CourseService.Domain.csproj", "CourseService/CourseService.Domain/"]
COPY ["CourseService/CourseService.Infrastructure/CourseService.Infrastructure.csproj", "CourseService/CourseService.Infrastructure/"]
COPY ["CourseService/CourseService.Persistence/CourseService.Persistence.csproj", "CourseService/CourseService.Persistence/"]
COPY ["Shared/Shared.Abstractions/Shared.Abstractions.csproj", "Shared/Shared.Abstractions/"]
COPY ["Shared/Shared.DTOs/Shared.DTOs.csproj", "Shared/Shared.DTOs/"]
COPY ["Shared/Shared.Events/Shared.Events.csproj", "Shared/Shared.Events/"]
COPY ["Shared/Shared.Protos/Shared.Protos.csproj", "Shared/Shared.Protos/"]

# Restore dependencies
RUN dotnet restore "CourseService/CourseService.Api/CourseService.Api.csproj"

# Copy all source files
COPY . .

# Build
RUN dotnet build "CourseService/CourseService.Api/CourseService.Api.csproj" -c Release -o /app/build

# Publish stage
FROM build AS publish
RUN dotnet publish "CourseService/CourseService.Api/CourseService.Api.csproj" -c Release -o /app/publish /p:UseAppHost=false

# Runtime stage
FROM mcr.microsoft.com/dotnet/aspnet:9.0 AS runtime
WORKDIR /app
COPY --from=publish /app/publish .

EXPOSE 5145 7253

ENTRYPOINT ["dotnet", "CourseService.Api.dll"]
