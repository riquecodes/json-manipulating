using ConsoleTableExt;
using JsonDisciplinasNotas;
using System.Globalization;
using System.Text.Json;

Console.OutputEncoding = System.Text.Encoding.UTF8;

var http = new HttpClient();

var alunos = await http.GetStringAsync("https://fmsampaio.github.io/helper-sites/json-examples/alunos.json");
var disciplinas = await http.GetStringAsync("https://fmsampaio.github.io/helper-sites/json-examples/disciplinas.json");

var alunosList = JsonSerializer.Deserialize<List<Aluno>>(alunos);
var disciplinasList = JsonSerializer.Deserialize<List<Boletim>>(disciplinas);
var relatorio = new List<object[]>();

Console.WriteLine("---MENU---");
Console.WriteLine("1 - Relatório de um aluno");
Console.WriteLine("2 - Relatório de uma disciplina");
Console.WriteLine("3 - Relatório geral");

Console.Write("Escolha uma opção: ");
var opcao = Console.ReadLine();

switch (opcao)
{
    case "1":
        Console.Write("Digite a matrícula do aluno: ");
        var matricula = Console.ReadLine();
        var aluno = alunosList?.FirstOrDefault(a => a.id == matricula);

        if (aluno == null)
        {
            Console.WriteLine("Aluno não encontrado.");
            break;
        }

        Console.WriteLine($"Aluno: {aluno.nome}");
        Console.WriteLine($"Matrícula: {aluno.id}");

        int totalCreditos = 0;
        double somaNotas = 0;
        int contadorNotas = 0;

        relatorio.Add(new object[]
        {
            "Código",
            "Disciplina",
            "Créditos",
            "Nota"
        }); 

        foreach (var dn in aluno.disciplinas ?? [])
        {
            var disc = disciplinasList?.FirstOrDefault(d => d.id == dn.id);
            if (disc == null)
            {
                continue;
            } 

            double notaFormatada = Math.Round(dn.nota, 1);

            relatorio.Add(new object[]
            {
                disc.id,
                disc.nome,
                disc.creditos,
                notaFormatada
            });

            totalCreditos += disc.creditos;
            somaNotas += dn.nota;
            contadorNotas++;
        }

        ConsoleTableBuilder
            .From(relatorio)
            .WithCharMapDefinition(CharMapDefinition.FramePipDefinition)
            .ExportAndWriteLine();

        double media = contadorNotas > 0 ? somaNotas / contadorNotas : 0.0;
        Console.WriteLine($"Total de créditos cursados: {totalCreditos}");
        Console.WriteLine($"Média geral: {Math.Round(media, 1)}");
        break;

    case "2":
        Console.Write("Digite o código da disciplina: ");
        var codigoDisciplina = Console.ReadLine();
        var discInfo = disciplinasList?.FirstOrDefault(d => d.id == codigoDisciplina);

        if (discInfo != null)
        {
            Console.WriteLine($"Disciplina: {discInfo.nome}");
            Console.WriteLine($"Código: {discInfo.id}");
            Console.WriteLine($"Créditos: {discInfo.creditos}");

            relatorio.Add(new object[]
            {
                "Matrícula",
                "Aluno",
                "Nota"
            });

            foreach (var alunoItem in alunosList ?? [])
            {
                var dn = alunoItem.disciplinas?.FirstOrDefault(d => d.id == codigoDisciplina);

                if (dn == null) 
                {
                    Console.WriteLine("Disciplina não encontrada.");
                    break;
                }
                
                relatorio.Add(new object[]
                {
                    alunoItem.id,
                    alunoItem.nome,
                    dn.nota
                });
            }

            ConsoleTableBuilder
                .From(relatorio)
                .WithCharMapDefinition(CharMapDefinition.FramePipDefinition)
                .ExportAndWriteLine();
        }
        break;

    case "3":
        relatorio.Add(new object[]
        {
            "Matrícula",
            "Nome",
            "Disciplinas",
            "Créditos Cursados",
            "Média Geral"
        });

        Console.WriteLine("Relatório Geral:");

        foreach (var alunoItem in alunosList ?? [])
        {
            int totalCreditosGeral = 0;
            double somaNotasGeral = 0;
            int contadorNotasGeral = 0;
            int contadorDisciplinasGeral = 0;

            foreach (var dn in alunoItem.disciplinas ?? [])
            {
                var disc = disciplinasList?.FirstOrDefault(d => d.id == dn.id);
                if (disc != null)
                {
                    totalCreditosGeral += disc.creditos;
                    somaNotasGeral += dn.nota;
                    contadorNotasGeral++;
                    contadorDisciplinasGeral++;
                }
            }
            double mediaGeral = Math.Round((contadorNotasGeral > 0 ? somaNotasGeral / contadorNotasGeral : 0.0), 1);
           
            relatorio.Add(new object[]
            {
                alunoItem.id,
                alunoItem.nome,
                contadorDisciplinasGeral,
                totalCreditosGeral,
                mediaGeral,
            });
        }

        ConsoleTableBuilder
                .From(relatorio)
                .WithCharMapDefinition(CharMapDefinition.FramePipDefinition)
                .ExportAndWriteLine();

        break;
}