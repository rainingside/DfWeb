export interface LoginUser{
    UserCode: string
    Token: string | null
}

export interface App{
    AppId: number,
    AppName: string
}

export interface AppNameSpace{
    NsId: number,
    NsName: string,
    AppId: number | null,
    InheritNsId: number | null,
    InheritNsName: string | null
}

export interface AppKv{
    KvId: number,
    Key: string,
    Value: string,
    Remarks: string | null,
    NsId: number,
    NsName: string
}