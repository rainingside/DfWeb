using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Mysqlx.Crud;
using SleetConfig.IService;
using SleetConfig.Models;
using SleetConfig.Models.RequestResponse.Admin;
using SleetGeneral.RequestResponse;
using ZstdSharp.Unsafe;

namespace SleetConfig.Server.Controllers;

[Route("api/[controller]/[action]")]
[ApiController]
public class AdminController : ControllerBase
{
    private readonly IAdminService _adminService;

    public AdminController(IAdminService adminService)
    {
        _adminService = adminService;
    }

    [HttpPost]
    [Authorize]
    public async Task<ActionResult<RrInterface<IList<App>>>> GetApps(GetAppsRequest request)
    {
        var rrGetApps = await _adminService.GetApps();
        if( ! rrGetApps.IsSuccess())
        {
            return RrInterfaceExtensions.Fail<IList<App>>(rrGetApps.Error!.Message);
        }
        return RrInterfaceExtensions.Success(rrGetApps.Result);
    }

    [HttpPost]
    [Authorize]
    public async Task<ActionResult<RrInterface<App>>> NewApp(NewAppRequest request)
    {
        var rrNewApp = await _adminService.NewApp(request.AppName);
        if( ! rrNewApp.IsSuccess())
        {
            return RrInterfaceExtensions.Fail<App>(rrNewApp.Error!.Message);
        }
        return RrInterfaceExtensions.Success(rrNewApp.Result);
    }

    [HttpPost]
    [Authorize]
    public async Task<ActionResult<RrInterface<App>>> AlterApp(AlterAppRequest request)
    {
        var rrAlterApp = await _adminService.AlterApp(request.AppId, request.AppName);
        if( ! rrAlterApp.IsSuccess())
        {
            return RrInterfaceExtensions.Fail<App>(rrAlterApp.Error!.Message);
        }
        return RrInterfaceExtensions.Success(rrAlterApp.Result);
    }

    [HttpPost]
    [Authorize]
    public async Task<ActionResult<RrInterface<int>>> DeleteApp(DeleteAppRequest request)
    {
        var rrDeleteApp = await _adminService.DeleteApp(request.AppId);
        if( ! rrDeleteApp.IsSuccess())
        {
            return RrInterfaceExtensions.Fail(rrDeleteApp.Error!.Message);
        }
        return RrInterfaceExtensions.Success();
    }

    [HttpPost]
    [Authorize]
    public async Task<ActionResult<RrInterface<IList<AppNameSpace>>>> GetPublicNameSpaces(GetPublicNameSpacesRequest request)
    {
        var rrGetPublicNameSpaces = await _adminService.GetPublicNameSpaces();
        if( ! rrGetPublicNameSpaces.IsSuccess())
        {
            return RrInterfaceExtensions.Fail<IList<AppNameSpace>>(rrGetPublicNameSpaces.Error!.Message);
        }
        return RrInterfaceExtensions.Success(rrGetPublicNameSpaces.Result);
    }

    [HttpPost]
    [Authorize]
    public async Task<ActionResult<RrInterface<IList<AppNameSpace>>>> GetAppNameSpaces(GetAppNameSpacesRequest request)
    {
        var rrResult = await _adminService.GetAppNameSpaces(request.AppId);
        if( ! rrResult.IsSuccess())
        {
            return RrInterfaceExtensions.Fail<IList<AppNameSpace>>(rrResult.Error!.Message);
        }
        return RrInterfaceExtensions.Success(rrResult.Result);
    }

    [HttpPost]
    [Authorize]
    public async Task<ActionResult<RrInterface<AppNameSpace>>> NewPublicNameSpace(NewPublicNameSpaceRequest request)
    {
        var rrResult = await _adminService.NewPublicNameSpace(request.NsName);
        if( ! rrResult.IsSuccess())
        {
            return RrInterfaceExtensions.Fail<AppNameSpace>(rrResult.Error!.Message);
        }
        return RrInterfaceExtensions.Success(rrResult.Result);
    }

    [HttpPost]
    [Authorize]
    public async Task<ActionResult<RrInterface<AppNameSpace>>> NewAppNameSpace(NewAppNameSpaceRequest request)
    {
        var rrResult = await _adminService.NewAppNameSpace(request.AppId, request.NsName, request.InheritNsId);
        if (!rrResult.IsSuccess())
        {
            return RrInterfaceExtensions.Fail<AppNameSpace>(rrResult.Error!.Message);
        }
        return RrInterfaceExtensions.Success(rrResult.Result);
    }

    [HttpPost]
    [Authorize]
    public async Task<ActionResult<RrInterface<AppNameSpace>>> AlterNameSpace(AlterNameSpaceRequest request)
    {
        var rrResult = await _adminService.AlterNameSpace(request.NsId, request.NsName, request.InheritNsId);
        if (!rrResult.IsSuccess())
        {
            return RrInterfaceExtensions.Fail<AppNameSpace>(rrResult.Error!.Message);
        }
        return RrInterfaceExtensions.Success(rrResult.Result);
    }

    [HttpPost]
    [Authorize]
    public async Task<ActionResult<RrInterface<int>>> DeleteNameSpace(DeleteNameSpaceRequest request)
    {
        var rrResult = await _adminService.DeleteNameSpace(request.NsId);
        if (!rrResult.IsSuccess())
        {
            return RrInterfaceExtensions.Fail(rrResult.Error!.Message);
        }
        return RrInterfaceExtensions.Success();
    }

    [HttpPost]
    [Authorize]
    public async Task<ActionResult<RrInterface<IList<AppKv>>>> GetPublicNameSpaceKvs(GetPublicNameSpaceKvsRequest request)
    {
        var rrResult = await _adminService.GetPublicNameSpaceKvs(request.NsId);
        if (!rrResult.IsSuccess())
        {
            return RrInterfaceExtensions.Fail<IList<AppKv>>(rrResult.Error!.Message);
        }
        return RrInterfaceExtensions.Success(rrResult.Result);
    }

    [HttpPost]
    [Authorize]
    public async Task<ActionResult<RrInterface<IList<AppKv>>>> GetAppKvs(GetAppKvsRequest request)
    {
        var rrResult = await _adminService.GetAppKvs(request.AppId, request.NsId);
        if (!rrResult.IsSuccess())
        {
            return RrInterfaceExtensions.Fail<IList<AppKv>>(rrResult.Error!.Message);
        }
        return RrInterfaceExtensions.Success(rrResult.Result);
    }

    [HttpPost]
    [Authorize]
    public async Task<ActionResult<RrInterface<AppKv>>> NewKv(NewKvRequest request)
    {
        var rrResult = await _adminService.NewKv(request.NsId, request.Key, request.Value, request.Remarks);
        if (!rrResult.IsSuccess())
        {
            return RrInterfaceExtensions.Fail<AppKv>(rrResult.Error!.Message);
        }
        return RrInterfaceExtensions.Success(rrResult.Result);
    }

    [HttpPost]
    [Authorize]
    public async Task<ActionResult<RrInterface<AppKv>>> AlterKv(AlterKvRequest request)
    {
        var rrResult = await _adminService.AlterKv(request.NsId, request.KvId, request.Key, request.Value, request.Remarks);
        if (!rrResult.IsSuccess())
        {
            return RrInterfaceExtensions.Fail<AppKv>(rrResult.Error!.Message);
        }
        return RrInterfaceExtensions.Success(rrResult.Result);
    }

    [HttpPost]
    [Authorize]
    public async Task<ActionResult<RrInterface<int>>> DeleteKv(DeleteKvRequest request)
    {
        var rrResult = await _adminService.DeleteKv(request.NsId, request.KvId);
        if (!rrResult.IsSuccess())
        {
            return RrInterfaceExtensions.Fail(rrResult.Error!.Message);
        }
        return RrInterfaceExtensions.Success();
    }
}
