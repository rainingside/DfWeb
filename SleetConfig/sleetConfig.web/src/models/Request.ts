/* eslint-disable @typescript-eslint/no-empty-object-type */

//#region Authentication

/**
 * 登录请求类
 */
export interface LoginRequest{
    /**
     * 账号
     */
    UserCode: string 
    /**
     * 密码
     */
    Password: string
}

export interface CheckSystemFirstUseRequest{    

}

export interface SystemInitRequest{

}

export interface AlterUserCodeRequest{
    NewUserCode: string
}

export interface ResetPasswordReuqest{
    OldPassword: string,
    NewPassword: string
}

//#endregion

//#region 应用

export interface GetAppsRequest{
    
}

export interface NewAppRequest{
    AppName: string
}

export interface AlterAppRequest{
    AppId: number,
    AppName: string
}

export interface DeleteAppRequest{
    AppId: number
}

//#endregion

//#region 命名空间

export interface GetPublicNameSpacesRequest{

}

export interface GetAppNameSpacesRequest{
    AppId: number
}

export interface NewPublicNameSpaceRequest{
    NsName: string
}

export interface NewAppNameSpaceRequest{
    AppId: number,
    NsName: string,
    InheritNsId?: number | null
}

export interface AlterNameSpaceRequest{
    NsId: number,
    NsName: string,
    InheritNsId?: number | null
}

export interface DeleteNameSpaceRequest{
    NsId: number
}

//#endregion

//#region Key-Value

export interface GetPublicNameSpaceKvsRequest{
    NsId?: number | null
}

export interface GetAppKvsRequest{
    AppId: number,
    NsId?: number | null
}

export interface NewKvRequest{
    NsId: number,
    Key: string,
    Value: string,
    Remarks?: string | null
}

export interface AlterKvRequest{
    NsId: number,
    KvId: number,
    Key: string,
    Value: string,
    Remarks?: string | null
}

export interface DeleteKvRequest{
    NsId: number,
    KvId: number
}

//#endregion
