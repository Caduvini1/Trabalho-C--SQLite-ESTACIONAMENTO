using System;
using System.Data.SQLite;





while (true)
{
    Console.WriteLine("Bem vindo ao estacionamento\n Para login digite (1) \n caso não tenha login digite (2): \n");
    if (!int.TryParse(Console.ReadLine(), out int escLogin))
    {
        Console.Clear(); Console.WriteLine("Digite novamente, dessa vez uma opção valida");
        continue;
    }
    switch (escLogin)
    {
        case 1:
            using (var conexao = new SQLiteConnection("Data Source=db.db;Version=3;"))
            {
                conexao.Open();

                Console.Write("Usuário: ");
                 string usuario = Console.ReadLine() ?? string.Empty;
                Console.Write("Digite a senha: ");
                string senha = Console.ReadLine() ?? string.Empty;
                
                string sql = "SELECT IsAdmin FROM Usuarios WHERE Nome = @Nome AND Senha = @Senha";

                using (var cmd = new SQLiteCommand(sql, conexao))
                {
                    cmd.Parameters.AddWithValue("@Nome", usuario);
                    cmd.Parameters.AddWithValue("@Senha", senha);

                    object result = cmd.ExecuteScalar();

                    if (result != null)
                    {
                        bool isAdmin = Convert.ToBoolean(result); // verifica se possui o IsAdmin no banco de dados

                        Console.Clear();
                        if (isAdmin)
                        {
                            Console.WriteLine(" Login de administrador realizado com sucesso!");

                            administrador();
                        }
                        else
                        {
                            Console.WriteLine(" Login de usuário comum realizado com sucesso!");

                            SistemaUsuario(usuario);
                        }
                    }
                    else
                    {
                        Console.Clear();
                        Console.WriteLine(" Usuário ou senha inválidos.");
                    }

                }

            }
            break;
        case 2:
            cadastro();
            break;
    }
    // função tela usuarios
    static void SistemaUsuario(string usuario)
    {


        while (true)
        {
            Console.Clear();
            Console.WriteLine($"Bem vindo {usuario}");
            Console.WriteLine("O que gostaria de fazer hoje?");
            Console.WriteLine("1 - Agendamento de vaga");
            Console.WriteLine("2 - Perfil");
            Console.WriteLine("3 - voltar ao menu");
            Console.Write("Escolha: ");

            if (!int.TryParse(Console.ReadLine(), out int escAgendamento))
            {
                Console.Clear();
                Console.WriteLine("Digite novamente, dessa vez uma opção válida");
                Console.ReadKey();
                continue;
            }

            switch (escAgendamento)
            {
                case 1:
                    Console.Clear();
                    Console.WriteLine("Qual horário deseja marcar?");
                    Console.WriteLine("1 - 8:00");
                    Console.WriteLine("2 - 10:00");
                    Console.WriteLine("3 - 12:00");
                    Console.Write("Escolha: ");

                    if (!int.TryParse(Console.ReadLine(), out int escHorario))
                    {
                        Console.Clear();
                        Console.WriteLine("Digite novamente, dessa vez uma opção válida");
                        Console.ReadKey();
                        break;
                    }
                    Console.WriteLine("qual vaga você deseja marcar? ");
                    Console.WriteLine("╔════════════════════════════╗\r\n║      ESTACIONAMENTO        ║\r\n╚════════════════════════════╝\r\n\r\n[1]  Vaga      [2]  Vaga      [3]  Vaga \r\n[4]  Vaga    [5]  Vaga      [6]  Vaga \r\n[7]  Vaga      [8]  Vaga    [9]  Vaga \r\n[10] Vaga ");
                    if (!int.TryParse(Console.ReadLine(), out int vaga))
                    {
                        Console.Clear();
                        Console.WriteLine("Digite novamente, dessa vez uma opção válida");
                        Console.ReadKey();
                        break;
                    }




                    switch (escHorario)
                    {
                        case 1:
                            using (var conexao = new SQLiteConnection("Data Source=db.db;Version=3;"))
                            {
                                conexao.Open();

                                string horario = "8:00";



                                string sqlCheck = "SELECT COUNT(*) FROM Reservas WHERE Vaga = @vaga";
                                using (var cmdCheck = new SQLiteCommand(sqlCheck, conexao))
                                {

                                    cmdCheck.Parameters.AddWithValue("@vaga", vaga);

                                    long count = (long)cmdCheck.ExecuteScalar();

                                    if (count > 0)
                                    {
                                        Console.Clear();
                                        Console.WriteLine($"A vaga {vaga} está ocupada!");
                                        Console.ReadKey();
                                        break;
                                    }
                                    else
                                    {

                                        // 2 - Inserir se estiver livre
                                        string sqlInsert = "INSERT INTO Reservas (Nome_usuario, Horario, Vaga, Ocupado) VALUES (@Nome_usuario,@horario, @vaga, @ocupado)";
                                        using (var reader = cmdCheck.ExecuteReader())

                                        {
                                            string nome_usuario = usuario;
                                            Console.WriteLine(nome_usuario);
                                             

                                            using (var cmdInsert = new SQLiteCommand(sqlInsert, conexao))
                                            {
                                                cmdInsert.Parameters.AddWithValue("@Nome_usuario", usuario);
                                                cmdInsert.Parameters.AddWithValue("@horario", horario);
                                                cmdInsert.Parameters.AddWithValue("@vaga", vaga);
                                                cmdInsert.Parameters.AddWithValue("@ocupado", 1);

                                                int linhas = cmdInsert.ExecuteNonQuery();

                                                Console.Clear();
                                                Console.WriteLine($"Horário {horario} agendado com sucesso ({linhas} linha(s) inserida(s)).");
                                                Console.ReadKey();
                                            }
                                        }
                                    }
                                }
                            }
                            break;
                        case 2:
                            using (var conexao = new SQLiteConnection("Data Source=db.db;Version=3;"))
                            {
                                conexao.Open();

                                string horario = "10:00";



                                string sqlCheck = "SELECT COUNT(*) FROM Reservas WHERE Vaga = @vaga";
                                using (var cmdCheck = new SQLiteCommand(sqlCheck, conexao))
                                {

                                    cmdCheck.Parameters.AddWithValue("@vaga", vaga);

                                    long count = (long)cmdCheck.ExecuteScalar();

                                    if (count > 0)
                                    {
                                        Console.Clear();
                                        Console.WriteLine($"A vaga {vaga} está ocupada!");
                                        Console.ReadKey();
                                        break;
                                    }
                                    else
                                    {

                                        // 2 - Inserir se estiver livre
                                        string sqlInsert = "INSERT INTO Reservas (Horario, Vaga, Ocupado) VALUES (@horario, @vaga, @ocupado)";
                                        using (var cmdInsert = new SQLiteCommand(sqlInsert, conexao))
                                        {
                                            cmdInsert.Parameters.AddWithValue("@horario", horario);
                                            cmdInsert.Parameters.AddWithValue("@vaga", vaga);
                                            cmdInsert.Parameters.AddWithValue("@ocupado", 1);

                                            int linhas = cmdInsert.ExecuteNonQuery();

                                            Console.Clear();
                                            Console.WriteLine($"Horário {horario} agendado com sucesso.");
                                            Console.ReadKey();
                                        }
                                    }
                                }
                            }
                            break;
                        case 3:
                            using (var conexao = new SQLiteConnection("Data Source=db.db;Version=3;"))
                            {
                                conexao.Open();

                                string horario = "10:00";



                                string sqlCheck = "SELECT COUNT(*) FROM Reservas WHERE Vaga = @vaga";
                                using (var cmdCheck = new SQLiteCommand(sqlCheck, conexao))
                                {

                                    cmdCheck.Parameters.AddWithValue("@vaga", vaga);

                                    long count = (long)cmdCheck.ExecuteScalar();

                                    if (count > 0)
                                    {
                                        Console.Clear();
                                        Console.WriteLine($"A vaga {vaga} está ocupada!");
                                        Console.ReadKey();
                                        break;
                                    }
                                    else
                                    {

                                        // 2 - Inserir se estiver livre
                                        string sqlInsert = "INSERT INTO Reservas (Horario, Vaga, Ocupado) VALUES (@horario, @vaga, @ocupado)";
                                        using (var cmdInsert = new SQLiteCommand(sqlInsert, conexao))
                                        {
                                            cmdInsert.Parameters.AddWithValue("@horario", horario);
                                            cmdInsert.Parameters.AddWithValue("@vaga", vaga);
                                            cmdInsert.Parameters.AddWithValue("@ocupado", 1);

                                            int linhas = cmdInsert.ExecuteNonQuery();

                                            Console.Clear();
                                            Console.WriteLine($"Horário {horario} agendado com sucesso.");
                                            Console.ReadKey();
                                        }
                                    }
                                }
                            }
                            break;


                    }
                    break;





                case 2:
                    Console.Clear();
                    Console.WriteLine("BEM VINDO AO PERFIL");

                    using (var conexao = new SQLiteConnection("Data Source=db.db;Version=3;"))
                    {
                        conexao.Open();

                        // puxando dados do usuário logado
                        string sql = "SELECT Nome, Senha, Telefone, Placa FROM Usuarios WHERE Nome = @Nome LIMIT 1";

                        using (var cmd = new SQLiteCommand(sql, conexao))
                        {
                            cmd.Parameters.AddWithValue("@Nome", usuario);

                            using (var reader = cmd.ExecuteReader())
                            {
                                if (reader.Read())
                                {
                                    string? nomeDb = reader["Nome"]?.ToString();
                                    string? senhaDb = reader["Senha"]?.ToString();
                                    string? telefoneDb = reader["Telefone"]?.ToString();
                                    string? placaDb = reader["Placa"]?.ToString();

                                    Console.WriteLine("=== PERFIL DO USUÁRIO ===");
                                    Console.WriteLine($"Nome: {nomeDb}");
                                    Console.WriteLine($"Senha: {senhaDb}");
                                    Console.WriteLine($"Telefone: {telefoneDb}");
                                    Console.WriteLine($"Placa: {placaDb}");
                                }
                                else
                                {
                                    Console.WriteLine("Usuário não encontrado.");
                                }

                            }
                        }
                    }

                    Console.ReadKey();
                    break;


                case 3:
                    Console.Clear();
                    Console.WriteLine("Você saiu da conta.");
                    Console.ReadKey();
                    return;
            }
        }
    }

    // função cadastro
    static void cadastro()
    {
        Console.Clear();
        Console.WriteLine("BEM VINDO AO CADASTRO!");
        Console.Write("Digite o nome de usuário: ");
        string usuario = Console.ReadLine() ?? string.Empty;

        Console.Write("Escreva uma senha: ");
        var senha = Console.ReadLine();

        Console.Write("Digite seu número de telefone: ");
        var telefone = Console.ReadLine();

        Console.Write("Qual a placa do seu carro: ");
        var placa = Console.ReadLine();

        using (var conexao = new SQLiteConnection("Data Source=db.db;Version=3;"))
        {
            conexao.Open();
            string sql = "INSERT INTO Usuarios (Nome, Senha, Telefone, Placa) VALUES (@Nome, @Senha, @Telefone, @Placa)";

            using (var cmd = new SQLiteCommand(sql, conexao))
            {
                cmd.Parameters.AddWithValue("@Nome", usuario);
                cmd.Parameters.AddWithValue("@Senha", senha);
                cmd.Parameters.AddWithValue("@Telefone", telefone);
                cmd.Parameters.AddWithValue("@Placa", placa);

                int linhas = cmd.ExecuteNonQuery();
                Console.Clear();
                Console.WriteLine("Cadastro realizado com sucesso!");
                Console.WriteLine("Linhas inseridas: " + linhas);
            }
        }

        Console.ReadKey();
    }

    static void administrador()
    {
        while (true)
        {
            Console.Clear();
            Console.WriteLine("Bem vindo ao estacionamento\n Gerenciar Usuario (1): \n Gerenciar Vagas (2): \n LOG-OUT (3)");
            if (!int.TryParse(Console.ReadLine(), out int escAdmin))
            {
                Console.Clear(); Console.WriteLine("Digite novamente, dessa vez uma opção valida");
                continue;
            }

            switch (escAdmin)
            {
                case 1:
                    Console.Clear();
                    Console.WriteLine("Gerenciar Usuários: ");
                    using (var conexao = new SQLiteConnection("Data Source=db.db;Version =3;"))
                    {

                        conexao.Open();
                        string sql = "SELECT  Nome, Telefone, Placa FROM Usuarios";
                        using (var cmd = new SQLiteCommand(sql, conexao))
                        using (var reader = cmd.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                string? nome = reader.GetString(0);
                                string telefone = reader["Telefone"].ToString();
                                string placa = reader["Telefone"].ToString();

                                Console.WriteLine($"Nome: {nome}, Tefone: {telefone}, placa: {placa}");

                            }
                        }
                        
                        Console.WriteLine("\nDigite o NOME do usuário que deseja deletar (ou pressione ENTER para cancelar): ");
                        string nomeUsuario = Console.ReadLine();

                        if (!string.IsNullOrWhiteSpace(nomeUsuario))
                        {
                            // 2. Deletar o usuário escolhido
                            string sqlDelete = "DELETE FROM Usuarios WHERE Nome = @Nome";
                            using (var cmdDelete = new SQLiteCommand(sqlDelete, conexao))
                            {
                                cmdDelete.Parameters.AddWithValue("@Nome", nomeUsuario);
                                int rowsAffected = cmdDelete.ExecuteNonQuery();

                                if (rowsAffected > 0)
                                {
                                    Console.Clear();
                                    Console.WriteLine(" Usuário deletado com sucesso!");
                                }
                                else
                                {
                                    Console.Clear();
                                    Console.WriteLine(" Nenhum usuário encontrado com esse nome.");
                                }
                            }
                        }
                        else
                        {
                            Console.Clear();
                            Console.WriteLine("Operação cancelada.");
                        }


                    }


                    Console.WriteLine("\nPressione qualquer tecla para voltar ao menu...");
                    Console.ReadKey();
                    break;
                case 2:
                    Console.Clear();
                    Console.WriteLine("__VAGAS__");
                    Console.WriteLine("Gerenciar Vagas: ");
                    using (var conexao = new SQLiteConnection("Data Source=db.db;Version =3;"))
                    {

                        conexao.Open();
                        string sql = "SELECT  horario, vaga, ocupado, Nome_usuario FROM Reservas";
                        using (var cmd = new SQLiteCommand(sql, conexao))
                        using (var reader = cmd.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                Console.Clear();
                                string Nome_usuario = reader["Nome_usuario"].ToString();
                                string? horario = reader["horario"].ToString();
                                string vaga = reader["vaga"].ToString();
                                string ocupado = reader["ocupado"].ToString();

                                Console.WriteLine($"Vagas ocupadas: quem agendou: {Nome_usuario}, {horario}, Tefone: {vaga}, placa: {ocupado}");


                                Console.WriteLine("\nDigite a vaga para a deletar ");
                                string vagas =  Console.ReadLine();
                                
                                if (!string.IsNullOrWhiteSpace(vagas))
                                {
                                    Console.Clear();
                                    // 2. Deletar o usuário escolhido
                                    string sqlDelete = "DELETE FROM Reservas WHERE vaga = @Vaga";
                                    using (var cmdDelete = new SQLiteCommand(sqlDelete, conexao))
                                    {
                                        cmdDelete.Parameters.AddWithValue("@Vaga", vagas);
                                        int rowsAffected = cmdDelete.ExecuteNonQuery();

                                        if (rowsAffected > 0)
                                        {
                                            Console.Clear();
                                            Console.WriteLine("Vaga deletada com sucesso!");
                                        }
                                        else
                                        {
                                            Console.Clear();
                                            Console.WriteLine(" Nenhuma vaga encontrada.");
                                        }
                                    }
                                }
                                else
                                {
                                    Console.Clear();
                                    Console.WriteLine("Operação cancelada.");
                                }


                            }


                            Console.WriteLine("\nPressione qualquer tecla para voltar ao menu...");
                            Console.ReadKey();
                            break;


                        }
                    }
                case 3:
                    Console.Clear();
                    return;
                    

            }
        }
    }
    }

    


    


   
