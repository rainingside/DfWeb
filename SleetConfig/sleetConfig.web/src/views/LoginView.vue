<script setup lang="ts">
    import { ref } from 'vue';
    import * as Api from '@/utils/ApiRequest';
    import { UserStore } from '@/stores/UserStore';
    import * as RouterHelper from '@/router';
    import * as CryptoHelper from '@/utils/CryptoHelper'

    const _userStore = UserStore();
    if(_userStore.IsLogin()){
        RouterHelper.RedirectToHome()
    }

    const _loginCode = ref('')
    const _passWord = ref('')
    const Login = async () => {
        const hashPassword = CryptoHelper.Sha256Hash(_passWord.value)
        const rr = await Api.Login({
            UserCode: _loginCode.value,
            Password: hashPassword
        });
        if(!rr.IsSuccess){
            _passWord.value = ''
            return
        }
        _userStore.SetLoginUser(rr.Result)
        RouterHelper.RedirectToHome()
    }
</script>

<template>
    <div class="main">
        <div class="header">
            <el-text class="title">配置中心</el-text>
        </div>
        <div class="form_container">
            <el-form label-width="50px" label-position="left" size="large">
                <el-form-item label="账号">
                    <el-input class="input" v-model="_loginCode"></el-input>
                </el-form-item>
                <el-form-item label="密码">
                    <el-input class="input" ref="_htmlPassword" v-model="_passWord" type="password" show-password></el-input>
                </el-form-item>
                <el-form-item>
                    <el-button @click="Login" style="width: 100px;">登录</el-button>
                </el-form-item>
            </el-form>
        </div>
    </div>
</template>

<style lang="scss" scoped>
    .main {
        display: grid;
        grid-template-columns: auto;
        grid-template-rows: 200px auto;
    }

    .header {
        display: flex;
        justify-content: center;
        align-items: center;
    }
    .title {
        font-size: 60px;
    }

    .form_container{
        display: flex;
        justify-content: center;
        align-items: center;
        height: 50vh;
    }
    .input{
        width: 300px;
    }
</style>