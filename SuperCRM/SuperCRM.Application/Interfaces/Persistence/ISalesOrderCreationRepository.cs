using Microsoft.Extensions.Logging;
using SuperCRM.Application.DTOs.SalesOrders;
using SuperCRM.Domain.Entities;

namespace SuperCRM.Application.Interfaces.Persistence
{
    public interface ISalesOrderCreationRepository
    {
        Task<SalesOrderDraft?> GetDraftWithLinesAsync(Guid draftId, CancellationToken cancellationToken = default);
        Task<Customer?> GetCustomerAsync(Guid customerId, CancellationToken cancellationToken = default);
        Task<CustomerBusiness?> GetCustomerBusinessAsync(Guid customerBusinessId, CancellationToken cancellationToken = default);
        Task<CustomerAddress?> GetHomeAddressAsync(Guid customerId, CancellationToken cancellationToken = default);
        Task<CustomerAddress?> GetBusinessAddressAsync(Guid customerBusinessId, CancellationToken cancellationToken = default);
        Task<CustomerBankAccount?> GetCustomerBankAccountAsync(Guid customerBankAccountId, CancellationToken cancellationToken = default);
        Task<List<Product>> GetProductsByIdsAsync(List<Guid> productIds, CancellationToken cancellationToken = default);
        Task<List<ProductBaseCommission>> GetActiveProductBaseCommissionsAsync(List<Guid> productIds, DateTime orderDate, CancellationToken cancellationToken = default);
        Task<List<Provider>> GetProvidersByIdsAsync(List<Guid> providerIds, CancellationToken cancellationToken = default);

        Task AddSaleAsync(Sale sale, CancellationToken cancellationToken = default);
        Task AddSaleLineAsync(SaleLine saleLine, CancellationToken cancellationToken = default);
        Task AddInstallmentScheduleAsync(InstallmentSchedule schedule, CancellationToken cancellationToken = default);

        Task<List<Sale>> GetSalesByIdsAsync(List<Guid> saleIds, CancellationToken cancellationToken = default);
        Task<List<SaleLine>> GetSaleLinesBySaleIdsAsync(List<Guid> saleIds, CancellationToken cancellationToken = default);
        Task<List<InstallmentSchedule>> GetInstallmentSchedulesBySaleLineIdsAsync(List<Guid> saleLineIds, CancellationToken cancellationToken = default);
        Task<CustomerAddress?> GetAddressByIdAsync(Guid addressId, CancellationToken cancellationToken = default);
        Task<string?> GetCountryNameAsync(int? countryId, CancellationToken cancellationToken = default);
        Task<string?> GetRegionNameAsync(int? regionId, CancellationToken cancellationToken = default);

        Task SaveChangesAsync(CancellationToken cancellationToken = default);

        Task<Agent?> GetAgentByUserIdAsync(
        Guid userId,
        CancellationToken cancellationToken = default);

        Task<bool> IsApprovedAgentAsync(Guid userId, CancellationToken cancellationToken = default);

        Task<(List<SalesOrderHistoryDto> Items, int TotalRecords)> GetSalesOrderHistoryAsync(
        Guid? soldByUserId,
        DateTime? orderDateFrom,
        DateTime? orderDateTo,
        byte? salesOrderStatus,
        string? salesOrderNo,
        int page,
        int pageSize,
        CancellationToken cancellationToken = default
        );

        Task<(List<SalesOrderHistoryDto> Items, int TotalRecords)> GetSalesOrderManageAsync(
        Guid? soldByUserId,
        DateTime? orderDateFrom,
        DateTime? orderDateTo,
        byte? salesOrderStatus,
        string? salesOrderNo,
        int page,
        int pageSize,
        string? AgentCode,
        CancellationToken cancellationToken = default
        );

        Task<Sale?> GetSaleForUpdateAsync(Guid saleId, CancellationToken cancellationToken = default);

        Task<List<SaleLine>> GetSaleLinesForUpdateAsync(Guid saleId, CancellationToken cancellationToken = default);

        Task<SalesOrderManagementDetailDto?> GetSalesOrderManagementDetailAsync(
            Guid saleId,
            CancellationToken cancellationToken = default);

        Task<List<AdminUserOptionDto>> GetAdminUsersAsync(
            CancellationToken cancellationToken = default);

        Task AddSalesOrderStatusHistoryAsync(
            SalesOrderStatusHistory history,
            CancellationToken cancellationToken = default);

        Task MarkCustomerEmailSentAsync(
        List<Guid> saleIds,
        CancellationToken cancellationToken = default);

        Task<AgentDashboardDto> GetAgentDashboardAsync(
        Guid currentUserId,
        CancellationToken cancellationToken = default);

        Task<AdminDashboardDto> GetAdminDashboardAsync(
        string searchMode,
        Guid? agentUserId,
        Guid? adminUserId,
        CancellationToken cancellationToken = default);

        Task<List<DashboardUserOptionDto>> GetAgentUserOptionsAsync(
            CancellationToken cancellationToken = default);

        Task<List<DashboardUserOptionDto>> GetAdminUserOptionsAsync(
            CancellationToken cancellationToken = default);

        Task<AgentsKpiDto> GetAgentsKpiAsync( DateTime orderDateFrom, DateTime orderDateTo, Guid? agentId,
        byte? salesOrderStatus, int page, int pageSize, CancellationToken cancellationToken = default);

        Task<AgentsKpiDto> GetAgentCommissionRepoAsync(DateTime startDate, DateTime endDate, Guid agentId, 
            int page, int pageSize, CancellationToken cancellationToken = default);

        Task SaveDraftLineSpecialNotesAsync(
        Guid salesOrderDraftId,
        List<SaveDraftLineSpecialNoteDto> notes,
        CancellationToken cancellationToken = default);

        Task<List<ProductVariantCommissionOverrideDto>> GetActiveProductVariantCommissionOverridesAsync(
        List<Guid> productIds,
        DateTime orderDate,
        CancellationToken cancellationToken = default);

        // END

    }
}
