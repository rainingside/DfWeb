import { PostApi } from "./AxiosHelper"
import type * as RequestModels from "@/models/Request"
import type * as DataModels from '@/models/Data'

//#region Authentication

const _urlLogin = "/api/Authentication/Login"
export async function Login(request: RequestModels.LoginRequest) {
    return await PostApi<RequestModels.LoginRequest,DataModels.LoginUser>(_urlLogin, request)
}

const _urlCheckSystemFirstUse = '/api/Authentication/CheckSystemFirstUse'
export async function CheckSystemFirstUse(request: RequestModels.CheckSystemFirstUseRequest) {
    return await PostApi<RequestModels.CheckSystemFirstUseRequest, boolean>(_urlCheckSystemFirstUse, request)
}

const _urlSystemInit = '/api/Authentication/SystemInit'
export async function SystemInit(request: RequestModels.SystemInitRequest) {
    return await PostApi<RequestModels.SystemInitRequest, number>(_urlSystemInit, request)
}

const _urlAlterUserCode = '/api/Authentication/AlterUserCode'
export async function AlterUserCode(request: RequestModels.AlterUserCodeRequest) {
    return await PostApi<RequestModels.AlterUserCodeRequest, number>(_urlAlterUserCode, request);
}

const _urlResetPassword = '/api/Authentication/ResetPassword'
export async function ResetPassword(request: RequestModels.ResetPasswordReuqest) {
    return await PostApi<RequestModels.ResetPasswordReuqest, number>(_urlResetPassword, request);
}

//#endregion

//#region 应用

const _urlGetApps = '/api/Admin/GetApps'
export async function GetApps(request: RequestModels.GetAppsRequest) {
    return await PostApi<RequestModels.GetAppsRequest, DataModels.App[]>(_urlGetApps, request);
}

const _urlNewApp = '/api/Admin/NewApp'
export async function NewApp(request: RequestModels.NewAppRequest) {
    return await PostApi<RequestModels.NewAppRequest, DataModels.App>(_urlNewApp, request);
}

const _urlAlterApp = '/api/Admin/AlterApp'
export async function AlterApp(request: RequestModels.AlterAppRequest) {
    return await PostApi<RequestModels.AlterAppRequest, DataModels.App>(_urlAlterApp, request);
}

const _urlDeleteApp = '/api/Admin/DeleteApp'
export async function DeleteApp(request: RequestModels.DeleteAppRequest) {
    return await PostApi<RequestModels.DeleteAppRequest, number>(_urlDeleteApp, request);
}

//#endregion

//#region 命名空间

const _urlGetPublicNameSpaces = '/api/Admin/GetPublicNameSpaces'
export async function GetPublicNameSpaces(request: RequestModels.GetPublicNameSpacesRequest) {
    return await PostApi<RequestModels.GetPublicNameSpacesRequest, DataModels.AppNameSpace[]>(_urlGetPublicNameSpaces, request);
}

const _urlGetAppNameSpaces = '/api/Admin/GetAppNameSpaces'
export async function GetAppNameSpaces(request: RequestModels.GetAppNameSpacesRequest) {
    return await PostApi<RequestModels.GetAppNameSpacesRequest, DataModels.AppNameSpace[]>(_urlGetAppNameSpaces, request);
}

const _urlNewPublicNameSpace = '/api/Admin/NewPublicNameSpace'
export async function NewPublicNameSpace(request: RequestModels.NewPublicNameSpaceRequest) {
    return await PostApi<RequestModels.NewPublicNameSpaceRequest, DataModels.AppNameSpace>(_urlNewPublicNameSpace, request);
}

const _urlNewAppNameSpace = '/api/Admin/NewAppNameSpace'
export async function NewAppNameSpace(request: RequestModels.NewAppNameSpaceRequest) {
    return await PostApi<RequestModels.NewAppNameSpaceRequest, DataModels.AppNameSpace>(_urlNewAppNameSpace, request);
}

const _urlAlterNameSpace = '/api/Admin/AlterNameSpace'
export async function AlterNameSpace(request: RequestModels.AlterNameSpaceRequest) {
    return await PostApi<RequestModels.AlterNameSpaceRequest, DataModels.AppNameSpace>(_urlAlterNameSpace, request);
}

const _urlDeleteNameSpace = '/api/Admin/DeleteNameSpace'
export async function DeleteNameSpace(request: RequestModels.DeleteNameSpaceRequest) {
    return await PostApi<RequestModels.DeleteNameSpaceRequest, DataModels.AppNameSpace>(_urlDeleteNameSpace, request);
}

//#endregion

//#region Key-Value

const _urlGetPublicNameSpaceKvs = '/api/Admin/GetPublicNameSpaceKvs'
export async function GetPublicNameSpaceKvs(request: RequestModels.GetPublicNameSpaceKvsRequest) {
    return await PostApi<RequestModels.GetPublicNameSpaceKvsRequest, DataModels.AppKv[]>(_urlGetPublicNameSpaceKvs, request);
}

const _urlGetAppKvs = '/api/Admin/GetAppKvs'
export async function GetAppKvs(request: RequestModels.GetAppKvsRequest) {
    return await PostApi<RequestModels.GetAppKvsRequest, DataModels.AppKv[]>(_urlGetAppKvs, request);
}

const _urlNewKv = '/api/Admin/NewKv'
export async function NewKv(request: RequestModels.NewKvRequest) {
    return await PostApi<RequestModels.NewKvRequest, DataModels.AppKv>(_urlNewKv, request);
}

const _urlAlterKv = '/api/Admin/AlterKv'
export async function AlterKv(request: RequestModels.AlterKvRequest) {
    return await PostApi<RequestModels.AlterKvRequest, DataModels.AppKv>(_urlAlterKv, request);
}

const _urlDeleteKv = '/api/Admin/DeleteKv'
export async function DeleteKv(request: RequestModels.DeleteKvRequest) {
    return await PostApi<RequestModels.DeleteKvRequest, DataModels.AppKv>(_urlDeleteKv, request);
}

//#endregion