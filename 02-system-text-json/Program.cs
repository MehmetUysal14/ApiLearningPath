using System;
using System.Text.Json;

var Person = new {Name = "Mehmet", Age = 22};
var JsonString = JsonSerializer.Serialize(Person);

Console.WriteLine(JsonString);

string name;
int age;

var AnonymousPerson = new {Name = "", Age = 0};
using JsonDocument doc = JsonDocument.Parse(JsonString);
JsonElement root = doc.RootElement;

name = root.GetProperty("Name").GetString();
age = root.GetProperty("Age").GetInt32();

Console.WriteLine($"Name: {name}, Age: {age}");