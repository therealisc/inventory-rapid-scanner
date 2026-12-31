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

var cladiriDbf = new Dbf();
var personalField = new DbfField("PERSONAL", DbfFieldType.Character, 12);
cladiriDbf.Fields.Add(personalField);
DbfRecord personalRecord = cladiriDbf.CreateRecord();

personalRecord.Data[0] = "R8";

cladiriDbf.Write("saga/1000/cladiri.dbf", DbfVersion.VisualFoxPro);

Console.WriteLine();

cladiriDbf.Read("saga/1000/cladiri.dbf");

foreach(DbfField field in cladiriDbf.Fields) 
{
	Console.Write($"{ field.Name } ");
}

//foreach(DbfRecord record in cladiriDbf.Records) 
//{
	//for(int i = 0;  i < dbf.Fields.Count; i++) 
	//{
		//Console.Write($"{ record[i] }        ");
	//}
//}
