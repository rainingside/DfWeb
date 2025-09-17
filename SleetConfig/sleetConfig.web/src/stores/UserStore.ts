import { ref } from 'vue'
import { defineStore as DefineStore } from 'pinia'
import * as RounterHelper from '@/router';
import type * as DataModels from '@/models/Data'

export const UserStore = DefineStore('user', () => {
  const LoginUser = ref<DataModels.LoginUser | null>(null);
  
  function SetLoginUser(loginUser: DataModels.LoginUser){
    LoginUser.value = loginUser
  }

  function IsLogin(){
    return LoginUser.value != null
  }

  function Logout(){
    LoginUser.value = null;
    RounterHelper.RedirectToLogin();
  }

  return { LoginUser, SetLoginUser, IsLogin, Logout }
},{
  persist: true, //启用持久化
})