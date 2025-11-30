namespace JsonDisciplinasNotas
{
    public class Aluno
    {
        public required string id { get; set; }
        public required string nome { get; set; }
        public List<DisciplinasNotas>? disciplinas { get; set; }
    }
}
