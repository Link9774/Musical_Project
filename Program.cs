// Screen Sound
string welcome = "Boas vindas ao Musicão Brabo";
//List <string> listaBandas = new List<string>{ "Korn", "Cartola", "Slipknot"};
Dictionary<string,List<int>> bandasRegistradas = new Dictionary<string,List<int>>();
bandasRegistradas.Add("Korn",new List<int>{10, 8 ,6});
bandasRegistradas.Add("Limp Bizkt",new List<int>{10, 9, 8});

void ExibirLogo()
{
    Console.WriteLine(@"
███╗░░░███╗██╗░░░██╗░██████╗██╗░█████╗░░█████╗░░█████╗░  ██████╗░██████╗░░█████╗░██████╗░░█████╗░
████╗░████║██║░░░██║██╔════╝██║██╔══██╗██╔══██╗██╔══██╗  ██╔══██╗██╔══██╗██╔══██╗██╔══██╗██╔══██╗
██╔████╔██║██║░░░██║╚█████╗░██║██║░░╚═╝███████║██║░░██║  ██████╦╝██████╔╝███████║██████╦╝██║░░██║
██║╚██╔╝██║██║░░░██║░╚═══██╗██║██║░░██╗██╔══██║██║░░██║  ██╔══██╗██╔══██╗██╔══██║██╔══██╗██║░░██║
██║░╚═╝░██║╚██████╔╝██████╔╝██║╚█████╔╝██║░░██║╚█████╔╝  ██████╦╝██║░░██║██║░░██║██████╦╝╚█████╔╝
╚═╝░░░░░╚═╝░╚═════╝░╚═════╝░╚═╝░╚════╝░╚═╝░░╚═╝░╚════╝░  ╚═════╝░╚═╝░░╚═╝╚═╝░░╚═╝╚═════╝░░╚════╝░");
 Console.WriteLine(welcome);
}
void Menu(){
    ExibirLogo();
    Console.WriteLine("Digite 1 para registrar uma banda");
    Console.WriteLine("Digite 2 para mostrar todas as bandas");
    Console.WriteLine("Digite 3 para avaliar uma banda");
    Console.WriteLine("Digite 4 para mostrar media de uma banda");
    Console.WriteLine("Digite 0 para sair");   

    Console.Write("\nDigite sua opção: ");
    string opcaoEscolhida = Console.ReadLine()!;
    int opcaoEscolhidaNum = int.Parse(opcaoEscolhida);
    switch(opcaoEscolhidaNum){
        case 1: RegistrarBanda();
            break;
        case 2: MostrarBandasRegistradas();
            break;
        case 3: AvaliarUmaBanda();
           break;
        case 4: MediaBanda();
            break; 
        case 0: 
        Console.WriteLine("Obrigado por usar Musicão Brabo");
        Console.WriteLine("Você escolheu a opção " + opcaoEscolhidaNum);
        break;
            
            default: Console.WriteLine("Opção invalida, escolhe certo ai.");
            break;
    }

        }
void RegistrarBanda(){
    Console.Clear();
    ExibirTituloDaOpcao("Registro das bandas");
    Console.Write("Digite o nome da banda que deseja registrar: ");
    string nomeDaBanda = Console.ReadLine()!;
    bandasRegistradas.Add(nomeDaBanda,new List<int>());
    Console.WriteLine($"A banda {nomeDaBanda} foi registrada com sucesso");
    Thread.Sleep(2000);
    Console.Clear();
    Menu();
}

void MostrarBandasRegistradas(){
    Console.Clear();
    ExibirTituloDaOpcao("Exibindo todas as bandas registradas");
   // for (int i = 0; i< listaBandas.Count; i++){
     //   Console.WriteLine($"Banda: {listaBandas[i]}");
    

   foreach(string banda in bandasRegistradas.Keys){
        Console.WriteLine($"Banda: {banda}");
}
    
    Console.WriteLine("\nPrecione qualquer tecla para voltar ao menu");
    Console.ReadKey();
    Console.Clear();
    Menu();
}

void AvaliarUmaBanda(){
    Console.Clear();
    ExibirTituloDaOpcao("Avaliar banda");
    Console.Write("Digite o nome da banda que deseja avaliar: ");
    string nomeDaBanda = Console.ReadLine()!;
    if (bandasRegistradas.ContainsKey(nomeDaBanda)){
        Console.Write($"Qual nota essa banda {nomeDaBanda} merece ?: ");
        int nota = int.Parse(Console.ReadLine()!);
        bandasRegistradas[nomeDaBanda].Add(nota);
        Console.WriteLine($"\nA nota foi registrada com sucesso para banda {nomeDaBanda}");
        Thread.Sleep(4000);
        Console.Clear();
        Menu();
    }else{
        Console.WriteLine($"A banda {nomeDaBanda} nãe foi encontrada.");
        Console.WriteLine("Digite uma tecla para voltar ao menu principal");
        Console.ReadKey();
        Console.Clear();
        Menu();
    }

}
void MediaBanda()
{
    Console.Clear();
    ExibirTituloDaOpcao("Media da Banda");
    Console.WriteLine("Digite o nome da banda que deseja ver a média");
    string nomeDaBanda = Console.ReadLine()!;
    if (bandasRegistradas.ContainsKey(nomeDaBanda))
    {
        List<int> notaDaBanda = bandasRegistradas[nomeDaBanda];
        Console.WriteLine($"\nA media da banda {nomeDaBanda} é {notaDaBanda.Average()}.");
        Console.WriteLine("Aperte qualquer tecla para voltar ao menu");
        Console.ReadKey();
        Menu();
    }
    else
    {
        Console.WriteLine($"A banda {nomeDaBanda} não foi encontrada.");
        Console.WriteLine("Aperte qualquer tecla para voltar ao menu");
        Console.ReadKey();
        Console.Clear();
        Menu();
    }
}

void ExibirTituloDaOpcao(string titulo){
    int numLetras = titulo.Length;
    string asteristicos = string.Empty.PadLeft(numLetras,'*');
    Console.WriteLine(asteristicos);
    Console.WriteLine(titulo);
    Console.WriteLine(asteristicos + "\n");
}




ExibirLogo();
Menu();
