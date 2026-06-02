using Microsoft.AspNetCore.Mvc;
using ReviroBackend.Application.DTOs.Company;
using ReviroBackend.Application.Interfaces;

namespace ReviroBackend.Api.Controllers;

[ApiController]
[Route("api/v1/[controller]")]
public class CompaniesController : ControllerBase
{
    private readonly ICompanyService _companyService;

    public CompaniesController(ICompanyService companyService)
    {
        _companyService = companyService;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<CompanyDto>>> GetCompanies()
    {
        var companies = await _companyService.GetAllCompaniesAsync();
        return Ok(companies);
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<CompanyDto>> GetCompany(int id)
    {
        var company = await _companyService.GetCompanyByIdAsync(id);
        return Ok(company);
    }

    [HttpPost("create")]
    public async Task<ActionResult<CompanyDto>> CreateCompany([FromBody] CreateCompanyDto dto)
    {
        var company = await _companyService.CreateCompanyAsync(dto);
        return CreatedAtAction(nameof(GetCompany), new { id = company.Id }, company);
    }

    [HttpPut("{id}")]
    public async Task<ActionResult<CompanyDto>> UpdateCompany(int id, [FromBody] UpdateCompanyDto dto)
    {
        var company = await _companyService.UpdateCompanyAsync(id, dto);
        return Ok(company);
    }

    [HttpDelete("{id}")]
    public async Task<ActionResult> DeleteCompany(int id)
    {
        await _companyService.DeleteCompanyAsync(id);
        return NoContent();
    }
}
