using System;
using dBASE.NET;

Dbf dbf = new Dbf();
dbf.Read("saga/1000/articole.dbf");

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

dbf = new Dbf();
DbfField field = new DbfField("ID", DbfFieldType.Character, 12);
dbf.Fields.Add(field);
DbfRecord record = dbf.CreateRecord();

record.Data[0] = "R8";
dbf.Write("saga/1000/cladiri.dbf", DbfVersion.VisualFoxPro);

Console.WriteLine();

Dbf dbf = new Dbf();
dbf.Read("saga/1000/cladiri.dbf");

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
