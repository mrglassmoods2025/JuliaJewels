using System;
using System.Data;
using System.Data.SqlClient;

namespace  JuliaJewels.DAL
{
    public enum DataProvider
    {
        SqlServer = 1
    }

    public sealed class DbManager: IDisposable
    {
        private IDbConnection _idbConnection;
        private IDataReader _idataReader;
        private IDbCommand _idbCommand;
        private DataProvider _providerType;
        private IDbTransaction _idbTransaction;
        private IDbDataParameter[]_idbParameters;
        private string _strConnection;
         public DbManager()
        {
 
        }
 
        public DbManager(DataProvider providerType)
        {
            this._providerType = providerType;
        }
 
        public DbManager(DataProvider providerType,string connectionString)
        {
            this._providerType = providerType;
            _strConnection = connectionString;
        }
 
        public IDbConnection Connection
        {
            get
            {
                return _idbConnection;
            }
        }
 
        public IDataReader DataReader
        {
            get
            {
                return _idataReader;
            }
            set
            {
                _idataReader = value;
            }
        }
 
        public DataProvider ProviderType
        {
            get
            {
                return _providerType;
            }
            set
            {
                _providerType = value;
            }
        }
 
        public string ConnectionString
        {
            get
            {
                return _strConnection;
            }
            set
            {
                _strConnection = value;
            }
        }
 
        public IDbCommand Command
        {
            get
            {
                return _idbCommand;
            }
            set
            {
                Command = value;
            }
        }
 
        public IDbTransaction Transaction
        {
            get
            {
                return _idbTransaction;
            }
        }
 
        public IDbDataParameter[]Parameters
        {
            get
            {
                return _idbParameters;
            }
           
        }
 
        public void Open()
        {
            _idbConnection = DbManagerFactory.GetConnection(_providerType);
            _idbConnection.ConnectionString = ConnectionString;
            if (_idbConnection.State != ConnectionState.Open)
            {
                _idbConnection.Open();
            }
            _idbCommand =DbManagerFactory.GetCommand(ProviderType);
            _idbCommand.Connection = _idbConnection;
        }
 
        public void Close()
        {
            if (_idbConnection.State !=ConnectionState.Closed)
            {
                _idbConnection.Close();
            }
        }
 
        public void Dispose()
        {
            GC.SuppressFinalize(this);
            Close();
            _idbCommand = null;
            _idbTransaction = null;
            _idbConnection = null;
        }
 
        public void CreateParameters(int paramsCount)
        {
            _idbParameters = new IDbDataParameter[paramsCount];
            _idbParameters = DbManagerFactory.GetParameters(ProviderType,paramsCount);
        }
 
        public void AddParameters(int index, string paramName, object objValue)
        {
            if (index < _idbParameters.Length)
            {
                _idbParameters[index].ParameterName =paramName;
                _idbParameters[index].Value = objValue;
            }
        }
 
        public void BeginTransaction()
        {
            if (_idbTransaction == null)
                _idbTransaction = DbManagerFactory.GetTransaction(ProviderType);
            _idbCommand.Transaction =_idbTransaction;
        }
 
        public void CommitTransaction()
        {
            if (_idbTransaction != null)
                _idbTransaction.Commit();
            _idbTransaction = null;
        }
 
        public IDataReader ExecuteReader(CommandType commandType, string commandText)
        {
            _idbCommand = DbManagerFactory.GetCommand(ProviderType);
            _idbCommand.Connection = Connection;
            
            PrepareCommand(_idbCommand, Connection, Transaction, commandType, commandText, Parameters);
            DataReader = _idbCommand.ExecuteReader();
            _idbCommand.Parameters.Clear();
            return DataReader;
        }
 
        public void CloseReader()
        {
            if (DataReader != null)
                DataReader.Close();
        }
 
        private static void AttachParameters(IDbCommand command, IDbDataParameter[]commandParameters)
        {
            foreach (IDbDataParameter idbParameter in commandParameters)
            {
                if ((idbParameter.Direction == ParameterDirection.InputOutput) && (idbParameter.Value == null))
                {
                    idbParameter.Value = DBNull.Value;
                }
                command.Parameters.Add(idbParameter);
            }
        }
        
        private static void PrepareCommand(IDbCommand command, IDbConnection connection, IDbTransaction transaction, CommandType commandType, string commandText,IDbDataParameter[]commandParameters)
        {
            command.Connection = connection;
            command.CommandText = commandText;
            command.CommandType = commandType;
 
            if (transaction != null)
            {
                command.Transaction = transaction;
            }
 
            if (commandParameters != null)
            {
                AttachParameters(command, commandParameters);
            }
        }
 
        public int ExecuteNonQuery(CommandType commandType, string commandText)
        {
            _idbCommand = DbManagerFactory.GetCommand(ProviderType);
            PrepareCommand(_idbCommand,Connection, Transaction, commandType, commandText,Parameters);
            if (_idbCommand.Connection.State != ConnectionState.Open)
            {
                _idbCommand.Connection.Open();    
            }
            int returnValue =_idbCommand.ExecuteNonQuery();
            _idbCommand.Parameters.Clear();
            return returnValue;
        }
 
        public object ExecuteScalar(CommandType commandType, string commandText)
        {
            _idbCommand =DbManagerFactory.GetCommand(ProviderType);
            PrepareCommand(_idbCommand,Connection, Transaction,commandType,commandText, Parameters);
            object returnValue = _idbCommand.ExecuteScalar();
            _idbCommand.Parameters.Clear();
            return returnValue;
        }
        public DataSet ExecuteDataSet(CommandType commandType, string commandText)
        {
            _idbCommand =DbManagerFactory.GetCommand(ProviderType);
            PrepareCommand(_idbCommand,Connection, Transaction, commandType, commandText, Parameters);
            IDbDataAdapter dataAdapter =DbManagerFactory.GetDataAdapter(ProviderType);
            dataAdapter.SelectCommand = _idbCommand;
            DataSet dataSet = new DataSet();
            dataAdapter.Fill(dataSet);
            _idbCommand.Parameters.Clear();
            return dataSet;
        }
    }
    public sealed class DbManagerFactory
    {
        public static IDbConnection GetConnection(DataProvider providerType)
        {
          IDbConnection iDbConnection;
          switch (providerType)
          {
            case DataProvider.SqlServer:
              iDbConnection = new SqlConnection();
              break;
            default:
              return null;
          }
          return iDbConnection;
        }     
        public static IDbCommand GetCommand(DataProvider providerType)
        {
          switch (providerType)
          {
            case DataProvider.SqlServer:
                    return new SqlCommand();
            default:
              return null;
          }
        }     
        public static IDbDataAdapter GetDataAdapter(DataProvider providerType)
        {
          switch (providerType)
          {
            case DataProvider.SqlServer:
              return new SqlDataAdapter();
            default:
              return null;
          }
        }     
        public static IDbTransaction GetTransaction(DataProvider providerType)
        {
          IDbConnection iDbConnection = GetConnection(providerType);
          IDbTransaction iDbTransaction =iDbConnection.BeginTransaction();
          return iDbTransaction;
        }
        public static IDataParameter GetParameter(DataProvider providerType)
        {
          IDataParameter iDataParameter = null;
          switch (providerType)
          {
            case DataProvider.SqlServer:
              iDataParameter = new SqlParameter();
              break;
          }
          return iDataParameter;
        }
     
        public static IDbDataParameter[]GetParameters(DataProvider providerType, int paramsCount)
        {
          IDbDataParameter[]idbParams = new IDbDataParameter[paramsCount];
     
          switch (providerType)
          {
            case DataProvider.SqlServer:
              for (int i = 0; i < paramsCount;++i)
              {
                idbParams[i] = new SqlParameter();
              }
              break;
           default:
              idbParams = null;
              break;
          }
          return idbParams;
        }
  }
}