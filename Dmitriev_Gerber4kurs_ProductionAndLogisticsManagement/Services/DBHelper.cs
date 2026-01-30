using Dmitriev_Gerber4kurs_ProductionAndLogisticsManagement.Model;

namespace Dmitriev_Gerber4kurs_ProductionAndLogisticsManagement.Services
{
    internal class DBHelper
    {
        private static Dmitriev_Gerber_PR10ProductionAndLogisticsManagementEntities _context;
        public static Dmitriev_Gerber_PR10ProductionAndLogisticsManagementEntities GetContext()
        {
            if (_context == null)
            {
                _context = new Dmitriev_Gerber_PR10ProductionAndLogisticsManagementEntities();
            }
            return _context;
        }
    }
}
