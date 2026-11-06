using System;
using System.Collections.Generic;
using System.Linq;

namespace FrontierDispatch.Core
{
    public sealed class WorldData
    {
        private readonly Dictionary<int,Location> _locations;
        private readonly Dictionary<int,List<Connection>> _connections;

        public WorldData(IEnumerable<Location> locations, IEnumerable<Connection> connections)
        {
            if (locations == null) throw new ArgumentNullException(nameof(locations));
            if (connections == null) throw new ArgumentNullException(nameof(connections));
            _locations = new List<Location>(locations).ToDictionary(location => location.Id, location => location);

            foreach (Connection connection in connections)
            {
                //_connections[connection];
            }
            //_connections = new List<Connection>(connections).ToDictionary(connection => connection.FromLocationId, connection => );
        }

        public IReadOnlyDictionary<int,Location> Locations => _locations;
        public IReadOnlyDictionary<int,List<Connection>> Connections => _connections;
    }
}
