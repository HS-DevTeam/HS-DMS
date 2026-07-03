INFRASTRUCTURE=DMS.Infrastructure
API=DMS.Api

migration:
	dotnet ef migrations add $(name) \
		--project $(INFRASTRUCTURE) \
		--startup-project $(API)

update:
	dotnet ef database update \
		--project $(INFRASTRUCTURE) \
		--startup-project $(API)

remove:
	dotnet ef migrations remove \
		--project $(INFRASTRUCTURE) \
		--startup-project $(API)

list:
	dotnet ef migrations list \
		--project $(INFRASTRUCTURE) \
		--startup-project $(API)

reset:
	dotnet ef database drop --force \
		--project $(INFRASTRUCTURE) \
		--startup-project $(API)

clean:
	dotnet clean

restore:
	dotnet restore

build:
	dotnet build
run:
	dotnet run --project $(API)
watch:
	dotnet watch run --project $(API)