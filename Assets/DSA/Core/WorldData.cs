using System;
using System.Collections.Generic;
using System.Linq;

namespace FrontierDispatch.Core
{
    public sealed class WorldData
    {
        private readonly Connection[] _connections;
        private readonly Dictionary<int,Location> _locations;
        private readonly Dictionary<int,List<Connection>> _connectionsDictionary;

        public WorldData(IEnumerable<Location> locations, IEnumerable<Connection> connections)
        {
            if (locations == null) throw new ArgumentNullException(nameof(locations));
            if (connections == null) throw new ArgumentNullException(nameof(connections));
            _locations = new List<Location>(locations).ToDictionary(location => location.Id, location => location);
            _connectionsDictionary = new Dictionary<int, List<Connection>>();
            _connections = connections.ToArray();
            
            foreach (Connection connection in connections)
            {
                if (!_connectionsDictionary.ContainsKey(connection.FromLocationId))
                {
                    _connectionsDictionary.Add(connection.FromLocationId,new List<Connection>());
                }
                _connectionsDictionary[connection.FromLocationId].Add(connection);
            }
            
        }

        public IReadOnlyList<Connection> TryGetConnection(int fromLocationId)
        {
            if (_connectionsDictionary.TryGetValue(fromLocationId, out List<Connection> list))
            {
                return list;
            }
            return new List<Connection>();
        }

        
        public IReadOnlyDictionary<int,Location> Locations => _locations;
        public IReadOnlyList<Connection> Connections => _connections;
    }
}
