// *** Dificultad: 1
string[] _Plano = new string[]
{
    "##### #######",
    "#           #",
    "#           #",
    "#           #",
    "#           #",
    "#           #",
    "#############"
};

var alto = _Plano.Length;
var ancho = _Plano[0].Length;
var dentro = ancho - 2;

for(int i = 0; i < alto; i++)
{
    for (int j = 0; j < ancho; j++)
    {
        Console.Write(_Plano[i][j]); 
        if(_Plano[i][j] != '#' && i!=0 && i!=alto-1)
        {
            Console.SetCursorPosition(j, i);
            Console.BackgroundColor = ConsoleColor.Blue;
            Console.Write(" ");
            Console.ResetColor();
        }        
    }
    Console.WriteLine("");
}
