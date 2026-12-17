namespace TerrariaQoL.Common
{
    public sealed class QueryHistory
    {
        public string LastQuery { get; private set; } = string.Empty;

        public void Record(string query)
        {
            LastQuery = query ?? string.Empty;
        }

        public string InitialQuery(bool remember)
        {
            if (remember)
            {
                return LastQuery;
            }

            LastQuery = string.Empty;
            return string.Empty;
        }

        public void Reset()
        {
            LastQuery = string.Empty;
        }
    }
}
