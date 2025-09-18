using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using static atividades_de_agregação_e_composição.Program;

namespace atividades_de_agregação_e_composição
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Autor autor = new Autor();
            Livro livro = new Livro();

            livro.autor = autor;
            livro.Titulo = "O diario de Anne Frank";
            autor.Nome = "Anne Frank";
            autor.Nacionalidade = "Alemanha";

            livro.ExibirLivro();

            Professor professor = new Professor();
            Disciplina disciplina = new Disciplina();

            disciplina.professor = professor;
            disciplina.NomeDisciplina = "Redação";
            professor.nomeP = "Roberta";

            disciplina.ExibirDisciplina();

            Cliente cliente = new Cliente();
            Pedido pedido = new Pedido();

            pedido.cliente = cliente;
            pedido.NumeroPedido = 3;
            cliente.nomeC = "José";
            cliente.CPF = 1234;

            pedido.ExibirPedido();

            Jogador jogador = new Jogador();
            Time time = new Time();

            time.jogador = jogador;
            time.NomeTime = "Inter Miami";
            jogador.NomeJ = "Lionel Messi";
            jogador.Posicao = "Atacante";

            time.ExibirTime();

            Medico medico = new Medico();
            Paciente paciente = new Paciente();

            paciente.medico = medico;
            paciente.NomeP = "Felipa";
            medico.NomeM = "Felipe";
            medico.Especialidade = "Otorrinolaringologista";

            paciente.ExibirPaciente();

            Empresa empresa = new Empresa();
            Funcionario funcionario = new Funcionario();

            empresa.funcionario = funcionario;
            empresa.NomeEmpresa = "Jeferson contruções";
            funcionario.NomeF = "Cleide";
            funcionario.Cargo = "Gerente do RH";

            empresa.exibirEmpresa();

            Aluno aluno = new Aluno();
            Curso curso = new Curso();

            curso.aluno = aluno;
            curso.NomeCurso = "Senac";
            aluno.NomeA = "Monica";
            aluno.Matricula = 1234567;

            curso.exibirCurso();

            Motorista motorista = new Motorista();
            Carro carro = new Carro();

            carro.motorista = motorista;
            carro.Modelo = "Ford";
            motorista.NomeM = "Veronica";
            motorista.CNH = 1234;

            Diretor diretor = new Diretor();
            Filme filme = new Filme();

            filme.diretor = diretor;
            filme.TituloF = "Até o último homem";
                diretor.NomeD = "Mel Gibson";
                diretor.NaciondalideadeD = "Estados Unidos";

            filme.ExibirFilme();

            Cantor cantor = new Cantor();
            Musica musica = new Musica();

            musica.cantor = cantor;
            musica.musica = "Where the Babies come from?";
            cantor.NomeCantora = "Melanie Martinez";
            cantor.Estilo = "Pop Alternativo";

            musica.ExibirMusica();
        }
        public class Autor
        {
            public string Nome;
            public string Nacionalidade;
        }
        public class Livro
        {
            public Autor autor;
            public string Titulo;

            public void ExibirLivro()
            {
                Console.WriteLine($"Titulo - {Titulo}, feito por {autor.Nome} da {autor.Nacionalidade}");
            }
        }
        public class Professor
        {
            public string nomeP;
            public string NacionalidadeP;
        }
        public class Disciplina
        {
            public Professor professor;
            public string NomeDisciplina;

            public void ExibirDisciplina()
            {
                Console.WriteLine($"Professora - {professor.nomeP} , da Disciplina {NomeDisciplina}");
            }
        }
        public class Cliente
        {
            public string nomeC;
            public int CPF;
        }
        public class Pedido
        {
            public Cliente cliente;
            public int NumeroPedido;

            public void ExibirPedido()
            {
                Console.WriteLine($"Cliente - {cliente.nomeC}, CPF: {cliente.CPF} e n° do pedido {NumeroPedido}");
            }
        }
        public class Jogador
        {
            public string NomeJ;
            public string Posicao;
        }
        public class Time
        {
            public Jogador jogador;
            public string NomeTime;

            public void ExibirTime()
            {
                Console.WriteLine($"Jogador - {jogador.NomeJ}, na posição {jogador.Posicao} joga no time {NomeTime}");
            }
        }
        public class Medico
        {
            public string NomeM;
            public string Especialidade;
        }
        public class Paciente
        {
            public Medico medico;
            public string NomeP;

            public void ExibirPaciente()
            {
                Console.WriteLine($"O medico {medico.NomeM} que faz {medico.Especialidade} atendeu a paciente {NomeP}");
            }
        }
        public class Funcionario
        {
            public string NomeF;
            public string Cargo;
        }
        public class Empresa
        {
            public Funcionario funcionario;
            public string NomeEmpresa;

            public void exibirEmpresa()
            {
                Console.WriteLine($"Empresa - {NomeEmpresa}, Funcionario {funcionario.NomeF} do cargo {funcionario.Cargo}");
            }
        }
        public class Aluno
        {
            public string NomeA;
            public int Matricula;
        }
        public class Curso
        {
            public Aluno aluno;
            public string NomeCurso;

            public void exibirCurso()
            {
                Console.WriteLine($"Curso - {NomeCurso}, o aluno {aluno.NomeA} se matriculou com a matricula {aluno.Matricula}");
            }
        }
        public class Motorista
        {
            public string NomeM;
            public int CNH;
        }
        public class Carro
        {
            public Motorista motorista;
            public string Modelo;

            public void exibirMotorista()
            {
                Console.WriteLine($"Carro - {Modelo}, do motorista {motorista.NomeM} com a CNH {motorista.CNH}");
            }
        }
        public class Diretor
        {
            public string NomeD;
            public string NaciondalideadeD;
        }
        public class Filme
        {
            public Diretor diretor;
            public string TituloF;
            public void ExibirFilme()
            {
                Console.WriteLine($"Filme - {TituloF}, do diretor {diretor.NomeD} dos {diretor.NaciondalideadeD}");
            }
        }
        public class Cantor
        {
            public string NomeCantora;
            public string Estilo;
        }
        public class Musica
        {
            public Cantor cantor;
            public string musica;

            public void ExibirMusica()
            {
                Console.WriteLine($"A cantora {cantor.NomeCantora} que canta {cantor.Estilo} fez a musica ' {musica} '");
            }
        }

    
        
    }
}

