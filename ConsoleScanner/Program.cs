using System;
using dBASE.NET;

//var articleSearchLogic = new ArticleSearchLogic();
//var nullDataAccess = new NullDataAccess();
//var dataAccess = new SqliteDataAccess();
//var dbfDataAccess = new DbfDataAccess();

Dbf dbf = new Dbf();
dbf.Read("saga/1000/articole.dbf");
DbfRecord record = dbf.CreateRecord();
//record.Data[0] = "HELLO";
//dbf.Write("saga/1000/articole.dbf", DbfVersion.VisualFoxPro);

foreach(DbfField field in dbf.Fields) 
{
	Console.Write($"{ field.Name } ");
}

foreach(DbfRecord record in dbf.Records) 
{
	for(int i = 0;  i < dbf.Fields.Count; i++) 
	{
		Console.Write($"{ record[i] }        ");
	}
}

//var tableName = "articole";
//var dbfLines = dbfDataAccess.ReadDbf($"{ tableName }.dbf");

//var storesTable = "gestiuni";
//var dbfStores = dbfDataAccess.ReadDbf($"{ storesTable }.dbf");

// TODO: refactor
//foreach (var dbfStore in dbfStores)
//{
	//Console.WriteLine(dbfStore.ToString());
//}

//string itemName = "";
//string itemBarcode = "";

//var sql = $@"CREATE TABLE { tableName } (
		//Id int PRIMARY KEY,
		//Name varchar(255) NOT NULL,
		//Barcode varchar(255) NOT NULL
		//);
		
		//CREATE TABLE { storesTable } (
		//Id int PRIMARY KEY,
		//Name varchar(255) NOT NULL,
		//Quantity decimal NOT NULL
		//)";

//dataAccess.InsertData(sql);

//int counter = 0;


return;
