import Axios from "axios";
import type { AxiosResponse } from "axios";
import * as CryptoHelper from '@/utils/CryptoHelper'
import type { RrBaseInterface, RrInterface } from "@/models/Response";
import { UserStore } from "@/stores/UserStore";
import * as RouterHelper from '@/router';
import * as FeedbackHelper from "@/utils/FeedbackHelper";
import * as ResponseCodes from '@/models/ResponseCodes'

const AxiosInstance = Axios.create({
    baseURL: import.meta.env.VITE_ApiURL,
    timeout: 100000
})

const userStore = UserStore()

//请求拦截器
AxiosInstance.interceptors.request.use(
  (config) => {
    FeedbackHelper.Loading();

    //header添加token
    const loginUser = userStore.LoginUser
    if (loginUser != null) {
      config.headers['Authorization'] = `Bearer ${loginUser.Token}`
    }

    //header添加时间戳、签名
    const requestPath = config.url;
    const timestamp = Date.now();
    const body = JSON.stringify(config.data);
    const plainSignature = `${requestPath}_${timestamp}_${body}_${import.meta.env.VITE_SignatureKey}`;
    const signature = CryptoHelper.Sha256Hash(plainSignature)
    config.headers['timestamp'] = timestamp;
    config.headers['signature'] = signature;
    console.log(plainSignature)

    return config;
  },
  (error) => {
    FeedbackHelper.CloseLoading()
    FeedbackHelper.ShowErrorMessageBox(error)
    return Promise.reject(error)
  }
)
//响应拦截器
AxiosInstance.interceptors.response.use(
  (response) => {
    FeedbackHelper.CloseLoading()
    const rr = response.data as RrBaseInterface
    if(!rr.IsSuccess)
    {
      if(rr.Code == ResponseCodes.JwtAuthenticationFailed){
        userStore.Logout()
        RouterHelper.RedirectToLogin()
      }
      else{
        FeedbackHelper.ShowErrorMessageBox(rr.Error)
      }
    }
    return response
  },
  (error) => {
    // 错误处理
    FeedbackHelper.CloseLoading()
    FeedbackHelper.ShowErrorMessageBox(error)
    return Promise.reject(error)
  }
);

export default AxiosInstance //导出axios实例

//导出post请求api方法
export async function PostApi<TReuqest,TResponse>(url: string, request:TReuqest) {
  const rr = await AxiosInstance.post<TReuqest, AxiosResponse<RrInterface<TResponse>>>(url, request);
  return rr.data;
}