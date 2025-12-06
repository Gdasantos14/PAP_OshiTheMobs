using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Mono.Data.Sqlite;
using System.Data;
using UnityEngine.UI;
using UnityEditor;
using UnityEngine.SceneManagement;
public class DB : MonoBehaviour
{
    public GameObject StartEnd;
    private string bd = "URI=file:./data.db";
    IDbConnection ligacaoBD;

    public void Ligacao()
    {
        ligacaoBD = new SqliteConnection(bd);
        ligacaoBD.Open();
    }

    public void CreateDatabase()
    {
        Ligacao();
        IDbCommand cmndTeste = ligacaoBD.CreateCommand();
        try
        {
            cmndTeste.CommandText = "SELECT * FROM Characters";
            IDataReader reader = cmndTeste.ExecuteReader();
            string existe = reader[0].ToString();
        }
        catch (System.Exception)
        {

            IDbCommand cmnd = ligacaoBD.CreateCommand();
            string q_criarTabelas = "CREATE TABLE IF NOT EXISTS Achievements " +
                              "(achID INTEGER PRIMARY KEY AUTOINCREMENT, title VARCHAR(50), " +
                              "description VARCHAR(200), state INTEGER);" +

                              "CREATE TABLE IF NOT EXISTS Boosts" +
                              "(boostId INTEGER PRIMARY KEY AUTOINCREMENT, " +
                              "charId INTEGER, name VARCHAR(200), " +
                              "description VARCHAR(200), chance INTEGER, state INTEGER);" +

                              "CREATE TABLE IF NOT EXISTS Characters " +
                              "(charId INTEGER PRIMARY KEY AUTOINCREMENT," +
                              "name VARCHAR(100), state INTEGER, active INTEGER);";
            cmnd.CommandText = q_criarTabelas;
            cmnd.ExecuteReader();
            ligacaoBD.Close();
        }
    }


    public void inserirDadosIniciais()
    {
        Ligacao();
        IDbCommand cmnd = ligacaoBD.CreateCommand();
        cmnd.CommandText = "INSERT INTO Characters (name, state, active) VALUES (@name, @state, @active)";
        cmnd.Parameters.Add(new SqliteParameter("@name", "Shishiro Botan"));
        cmnd.Parameters.Add(new SqliteParameter("@state", 0));
        cmnd.Parameters.Add(new SqliteParameter("@active", 0));
        cmnd.ExecuteNonQuery();
        IDbCommand cmnd2 = ligacaoBD.CreateCommand();
        cmnd2.CommandText = "INSERT INTO Characters (name, state, active) VALUES (@name, @state, @active)";
        cmnd2.Parameters.Add(new SqliteParameter("@name", "Amelia Watson"));
        cmnd2.Parameters.Add(new SqliteParameter("@state", 0));
        cmnd2.Parameters.Add(new SqliteParameter("@active", 0));
        cmnd2.ExecuteNonQuery();
        IDbCommand cmnd3 = ligacaoBD.CreateCommand();
        cmnd3.CommandText = "INSERT INTO Boosts (charId, name, description, chance, state) VALUES (@charId, @name, @description, @chance, @state)";
        cmnd3.Parameters.Add(new SqliteParameter("@charId", 1));
        cmnd3.Parameters.Add(new SqliteParameter("@name", "Estatisticas dos itens + 10%"));
        cmnd3.Parameters.Add(new SqliteParameter("@description", "Todas as estaticas dos itens +10% para este personagem"));
        cmnd3.Parameters.Add(new SqliteParameter("@chance", 15));
        cmnd3.Parameters.Add(new SqliteParameter("@state", 0));
        cmnd3.ExecuteNonQuery();
        IDbCommand cmnd4 = ligacaoBD.CreateCommand();
        cmnd4.CommandText = "INSERT INTO Boosts (charId, name, description, chance, state) VALUES (@charId, @name, @description, @chance, @state)";
        cmnd4.Parameters.Add(new SqliteParameter("@charId", 1));
        cmnd4.Parameters.Add(new SqliteParameter("@name", "Dano causado + 10%"));
        cmnd4.Parameters.Add(new SqliteParameter("@description", "Dano vindo diretamente do jogador + 10%"));
        cmnd4.Parameters.Add(new SqliteParameter("@chance", 25));
        cmnd4.Parameters.Add(new SqliteParameter("@state", 0));
        cmnd4.ExecuteNonQuery();
        IDbCommand cmnd5 = ligacaoBD.CreateCommand();
        cmnd5.CommandText = "INSERT INTO Boosts (charId, name, description, chance, state) VALUES (@charId, @name, @description, @chance, @state)";
        cmnd5.Parameters.Add(new SqliteParameter("@charId", 1));
        cmnd5.Parameters.Add(new SqliteParameter("@name", "Estatisticas iniciais + 20%"));
        cmnd5.Parameters.Add(new SqliteParameter("@description", "Todas as estatisticas iniciais, exceto vida, aumentadas em 20%"));
        cmnd5.Parameters.Add(new SqliteParameter("@chance", 60));
        cmnd5.Parameters.Add(new SqliteParameter("@state", 0));
        cmnd5.ExecuteNonQuery();
        IDbCommand cmnd6 = ligacaoBD.CreateCommand();
        cmnd6.CommandText = "INSERT INTO Boosts (charId, name, description, chance, state) VALUES (@charId, @name, @description, @chance, @state)";
        cmnd6.Parameters.Add(new SqliteParameter("@charId", 2));
        cmnd6.Parameters.Add(new SqliteParameter("@name", "Estatisticas dos itens + 10%"));
        cmnd6.Parameters.Add(new SqliteParameter("@description", "Todas as estaticas dos itens +10% para este personagem"));
        cmnd6.Parameters.Add(new SqliteParameter("@chance", 15));
        cmnd6.Parameters.Add(new SqliteParameter("@state", 0));
        cmnd6.ExecuteNonQuery();
        IDbCommand cmnd7 = ligacaoBD.CreateCommand();
        cmnd7.CommandText = "INSERT INTO Boosts (charId, name, description, chance, state) VALUES (@charId, @name, @description, @chance, @state)";
        cmnd7.Parameters.Add(new SqliteParameter("@charId", 2));
        cmnd7.Parameters.Add(new SqliteParameter("@name", "Dano causado + 10%"));
        cmnd7.Parameters.Add(new SqliteParameter("@description", "Dano vindo diretamente do jogador + 10%"));
        cmnd7.Parameters.Add(new SqliteParameter("@chance", 25));
        cmnd7.Parameters.Add(new SqliteParameter("@state", 0));
        cmnd7.ExecuteNonQuery();
        IDbCommand cmnd8 = ligacaoBD.CreateCommand();
        cmnd8.CommandText = "INSERT INTO Boosts (charId, name, description, chance, state) VALUES (@charId, @name, @description, @chance, @state)";
        cmnd8.Parameters.Add(new SqliteParameter("@charId", 2));
        cmnd8.Parameters.Add(new SqliteParameter("@name", "Estatisticas iniciais + 20%"));
        cmnd8.Parameters.Add(new SqliteParameter("@description", "Todas as estatisticas iniciais, exceto vida, aumentadas em 20%"));
        cmnd8.Parameters.Add(new SqliteParameter("@chance", 60));
        cmnd8.Parameters.Add(new SqliteParameter("@state", 0));
        cmnd8.ExecuteNonQuery();
        IDbCommand cmnd9 = ligacaoBD.CreateCommand();
        cmnd9.CommandText = "INSERT INTO Achievements (title, description, state) VALUES (@title, @description, @state)";
        cmnd9.Parameters.Add(new SqliteParameter("@title", "Perdido"));
        cmnd9.Parameters.Add(new SqliteParameter("@description", "Nao ha mapa"));
        cmnd9.Parameters.Add(new SqliteParameter("@state", 0));
        cmnd9.ExecuteNonQuery();
        IDbCommand cmnd10 = ligacaoBD.CreateCommand();
        cmnd10.CommandText = "INSERT INTO Achievements (title, description, state) VALUES (@title, @description, @state)";
        cmnd10.Parameters.Add(new SqliteParameter("@title", "Desconhecido"));
        cmnd10.Parameters.Add(new SqliteParameter("@description", "Nao sabes a vida, moedas, bombas e chaves"));
        cmnd10.Parameters.Add(new SqliteParameter("@state", 0));
        cmnd10.ExecuteNonQuery();
        IDbCommand cmnd11 = ligacaoBD.CreateCommand();
        cmnd11.CommandText = "INSERT INTO Achievements (title, description, state) VALUES (@title, @description, @state)";
        cmnd11.Parameters.Add(new SqliteParameter("@title", "Peso Pluma"));
        cmnd11.Parameters.Add(new SqliteParameter("@description", "Aumenta a velocidade e o dano, mas diminui a vida"));
        cmnd11.Parameters.Add(new SqliteParameter("@state", 0));
        cmnd11.ExecuteNonQuery();
        IDbCommand cmnd12 = ligacaoBD.CreateCommand();
        cmnd12.CommandText = "INSERT INTO Achievements (title, description, state) VALUES (@title, @description, @state)";
        cmnd12.Parameters.Add(new SqliteParameter("@title", "Sumo"));
        cmnd12.Parameters.Add(new SqliteParameter("@description", "Aumenta a vida e o tamanho das balas em troca da velocidade"));
        cmnd12.Parameters.Add(new SqliteParameter("@state", 0));
        cmnd12.ExecuteNonQuery();
        IDbCommand cmnd13 = ligacaoBD.CreateCommand();
        cmnd13.CommandText = "INSERT INTO Achievements (title, description, state) VALUES (@title, @description, @state)";
        cmnd13.Parameters.Add(new SqliteParameter("@title", "Cego"));
        cmnd13.Parameters.Add(new SqliteParameter("@description", "Visão reduzida dentro de cada sala"));
        cmnd13.Parameters.Add(new SqliteParameter("@state", 0));
        cmnd13.ExecuteNonQuery();
        IDbCommand cmnd14 = ligacaoBD.CreateCommand();
        cmnd14.CommandText = "INSERT INTO Achievements (title, description, state) VALUES (@title, @description, @state)";
        cmnd14.Parameters.Add(new SqliteParameter("@title", "Hardcore"));
        cmnd14.Parameters.Add(new SqliteParameter("@description", "Estatisticas inicais reduzidas e ha menos vida"));
        cmnd14.Parameters.Add(new SqliteParameter("@state", 0));
        cmnd14.ExecuteNonQuery();
    }

    public string GetUsername()
    {
        Ligacao();
        IDbCommand cmnd = ligacaoBD.CreateCommand();
        cmnd.CommandText = "SELECT username FROM Jogador";
        IDataReader reader = cmnd.ExecuteReader();
        string username = reader[0].ToString();
        ligacaoBD.Close();
        return username;
    }
}
