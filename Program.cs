// See https://aka.ms/new-console-template for more information
// Eu estou usando uma versão nova do Console C# no Visual Studio, a interface mudou. Talvez o código não funcione em versões anteriores (?)

using System;
using Template_Method_Sort.Comparers;

string[] strList = {
"Sao Paulo",
"Minas Gerais",
"Rio de Janeiro",
"Bahia",
"Parana",
"Rio Grande do Sul",
"Pernambuco",
"Ceara",
"Para",
"Goias",
};

var lastComp = new LastCharComp();
var sizeComp = new CharSizeComp();

Array.Sort(strList, lastComp);
Console.WriteLine("Sortando pelo ultimo char");
Console.WriteLine("");
foreach (string str in strList)
{
    Console.WriteLine(str);
}
Console.WriteLine("");

Console.WriteLine("Sortando pelo tamanho");
Console.WriteLine("");
Array.Sort(strList, sizeComp);
foreach (string str in strList)
{
    Console.WriteLine(str);
}

