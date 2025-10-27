using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CreationalPatterns.Singletone
{
    public sealed class BadDatabaseConnection
    {
        private static BadDatabaseConnection? _instance;
        private bool _connected;

        private BadDatabaseConnection()
        {
        }

        public static BadDatabaseConnection GetInstance()
        {
            _instance ??= new BadDatabaseConnection();

            return _instance;
        }

        public void Connect()
        {
            if (!_connected)
            {
                _connected = true;
                Console.WriteLine("Connected to the database");
                return;
            }

            Console.WriteLine("Connection is already active");
        }
    }
}
