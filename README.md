# timesheet
# using React Vite for front end, .NET C# for back end, PostgreSQL for database
# db: timesheet / user: timesheet / pass: timesheet
# to start react vite:
  cd web
  npm run dev
# to start backend service:
  dotnet run --project Timesheet.Api
# start postgres(using docker):
  #psql -h localhost -p 5434 -U timesheet -d timesheet (password is timesheet)
