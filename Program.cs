using CachorroSQL;

var cs = @"Server=localhost\SQLEXPRESS;Database=CRUDdb;Trusted_Connection=True;";

Db.ConnectionString = cs;

var service = new CachorroService();
service.Executar();
