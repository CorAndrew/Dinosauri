namespace Dinosauri;

using System;
using static System.Console;

enum TipoDinosauro { 
    Brontosauro, 
    Triceratopo, 
    Pterodattilo, 
    Trex, 
    Stegosauro }
enum Taglia { 
    Piccolo, 
    Medio, 
    Grande }

struct Dinosauro
{
    public int codice;
    public TipoDinosauro tipo;
    public Taglia taglia;
    public int età;
    public int forza;
    public string proprietario;

    public Dinosauro(int c, TipoDinosauro t, Taglia ta, int e, int f, string p)
    {
        codice = c;
        tipo = t;
        taglia = ta;
        età = e;
        forza = f;
        proprietario = p;
    }

    public string Stampa()
    {
        return $"Cod: {codice} | Tipo: {tipo} | Taglia: {taglia} | Età: {età} | Forza: {forza} | Proprietario: {proprietario}";
    }
}

class Program
{
    static void Main()
    {
        Dinosauro[] Recinto = new Dinosauro[10];
        string scelta;
        bool caricato = false;

        do
        {
            WriteLine("MENU DINOSAURESCO");
            WriteLine("0: Riempi recinto | 1: Sostituisci | 2: Scambia proprietari | 3: Visualizza tutto");
            WriteLine("4: Filtra per Tipo | 5: Filtra per Taglia | 6: Esci");
            Write("Scegli un'opzione: ");
            scelta = ReadLine();

            switch (scelta)
            {
                case "0":
                    Riempi(Recinto);
                    caricato = true;
                    break;
                case "1":
                    if (caricato)                    
                        Sostituisci(Recinto);                    
                    else 
                        WriteLine("Recinto vuoto!");
                    break;
                case "2":
                    if (caricato) 
                        Scambia(Recinto);
                    else 
                        WriteLine("Recinto vuoto!");
                    break;
                case "3":
                    if (caricato)
                        Visualizza(Recinto);
                    else
                        WriteLine("Recinto vuoto!");
                    break;
                case "4":
                    if (caricato)
                        FiltraPerTipo(Recinto);
                    else
                        WriteLine("Recinto vuoto!");
                    break;
                case "5":
                    if (caricato) 
                        FiltraPerTaglia(Recinto);
                    else 
                        WriteLine("Recinto vuoto!");
                    break;
                default:
                    WriteLine("Programma terminato");
                    break;
            }
        } while (scelta != "6");
    }

    static void Riempi(Dinosauro[] Recinto)
    {
        for (int i = 0; i < Recinto.Length; i++)
        {
            Recinto[i] = Crea(i);
            WriteLine("Dinosauro messo nel recinto!");
        }
    }

    // Funzione per creare un dinosauro (usata in Riempi e Sostituisci)
    static Dinosauro Crea(int i)
    {
        bool x;
        int c, t, ta, e, f;
        string p;

        do
        {
            Write($"Inserisci codice per dinosauro {i + 1}: ");
            x = int.TryParse(ReadLine(), out c);
        } while (!x || c < 0);

        do
        {
            Write("Tipo (0:Brontosauro, 1:Triceratopo, 2:Pterodattilo, 3:Trex, 4:Stegosauro): ");
            x = int.TryParse(ReadLine(), out t);
        } while (!x || t < 0 || t > 4);

        do
        {
            Write("Taglia (0:Piccolo, 1:Medio, 2:Grande): ");
            x = int.TryParse(ReadLine(), out ta);
        } while (!x || ta < 0 || ta > 2);

        do
        {
            Write("Età: ");
            x = int.TryParse(ReadLine(), out e);
        } while (!x || e < 0);

        do
        {
            Write("Forza (1-100): ");
            x = int.TryParse(ReadLine(), out f);
        } while (!x || f < 1 || f > 100);

        do
        {
            Write("Proprietario: ");
            p = ReadLine();
        } while (string.IsNullOrEmpty(p));

        return new Dinosauro(c, (TipoDinosauro)t, (Taglia)ta, e, f, p);
    }

    static void Sostituisci(Dinosauro[] Recinto)
    {
        Write("Inserisci il codice del dinosauro da sostituire: ");
        int cod = int.Parse(ReadLine());
        for (int i = 0; i < Recinto.Length; i++)
        {
            if (Recinto[i].codice == cod)
            {
                Recinto[i] = Crea(i);
                WriteLine("Sostituzione effettuata!");
                return;
            }
        }
        WriteLine("Codice non trovato.");
    }

    static void Scambia(Dinosauro[] Recinto)
    {
        Write("Inserisci codice primo dinosauro: ");
        int cod1 = int.Parse(ReadLine());
        Write("Inserisci codice secondo dinosauro: ");
        int cod2 = int.Parse(ReadLine());

        int id1 = -1, id2 = -1;
        for (int i = 0; i < Recinto.Length; i++)
        {
            if (Recinto[i].codice == cod1) id1 = i;
            if (Recinto[i].codice == cod2) id2 = i;
        }

        if (id1 != -1 && id2 != -1)
        {
            string temp = Recinto[id1].proprietario;
            Recinto[id1].proprietario = Recinto[id2].proprietario;
            Recinto[id2].proprietario = temp;
            WriteLine("Scambio proprietari riuscito!");
        }
        else WriteLine("Uno o entrambi i codici non trovati.");
    }

    static void Visualizza(Dinosauro[] Recinto)
    {
        foreach (var d in Recinto) WriteLine(d.Stampa());
    }

    static void FiltraPerTipo(Dinosauro[] Recinto)
    {
        Write("Inserisci tipo da filtrare (0-4): ");
        TipoDinosauro t = (TipoDinosauro)int.Parse(ReadLine());
        foreach (var d in Recinto)
            if (d.tipo == t) WriteLine(d.Stampa());
    }

    static void FiltraPerTaglia(Dinosauro[] Recinto)
    {
        Write("Inserisci taglia da filtrare (0-2): ");
        Taglia ta = (Taglia)int.Parse(ReadLine());
        foreach (var d in Recinto)
            if (d.taglia == ta) WriteLine(d.Stampa());
    }
}