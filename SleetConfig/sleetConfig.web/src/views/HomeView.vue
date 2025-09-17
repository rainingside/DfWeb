<script setup lang="ts">
    import { RouterView } from 'vue-router'
    import { UserStore } from '@/stores/UserStore'
    import * as RouterHelper from '@/router'
    import { onMounted, ref } from 'vue';

    const _userStore = UserStore();

    const _userCode = ref('')
    if(_userStore.LoginUser != null){
        _userCode.value = _userStore.LoginUser.UserCode
    }

    const HandleHeaderCommand = async (command: string) => {
        if(command == 'Logout'){
            await Logout()
        }
    }

    const Logout = async () => {
        if(_userStore.IsLogin()){
            _userStore.Logout()
        }
        RouterHelper.RedirectToLogin()
    }

    onMounted(()=>{
        RouterHelper.RedirectToWelcome()
    })
</script>

<template>
    <div class="main">
        <div class="header">
            <div class="headerLeft">
                <el-text class="title">配置中心</el-text>
            </div>
            <div class="headerMid"></div>
            <div class="headerRight">
                <el-dropdown size="large" trigger="click" @command="HandleHeaderCommand">
                    <span style="cursor: pointer;">{{ _userCode }} 
                        <el-icon class="el-icon--right">
                            <arrow-down />
                        </el-icon>
                    </span>
                    <template #dropdown>
                        <el-dropdown-menu>
                            <el-dropdown-item command="Logout">登出</el-dropdown-item>
                        </el-dropdown-menu>
                    </template>
                </el-dropdown>
            </div>
        </div>
        <div class="nav">
            <el-menu router style="background-color: transparent;">
                <el-menu-item index="/home/appManage">应用管理</el-menu-item>
                <el-menu-item index="/home/kvManage">配置管理</el-menu-item>
                <el-sub-menu>
                    <template #title>
                        <span>系统设置</span>
                    </template>
                     <el-menu-item index="/home/resetPassword">重置密码</el-menu-item>
                </el-sub-menu>
                <el-menu-item index="/about">关于</el-menu-item>
            </el-menu>
        </div>
        <div class="content">
            <RouterView class="routerView" />
        </div>
    </div>
</template>

<style lang="scss" scoped>
    .main {
        display: grid;
        grid-template-columns: 300px auto;
        grid-template-rows: 50px auto;
        height: 100%;
        width: 100%;
        padding: 0;
        margin: 0;
    }
    .header {
        grid-column: span 2;
        display: grid;
        grid-template-rows: auto;
        grid-template-columns: 300px auto 300px;
        padding: 0;
        margin: 0;
        border-bottom: 1px solid;
    }

    .headerLeft {
        display: flex;
        align-items: center;
    }
    .headerRight {
        display: flex;
        flex-direction: row-reverse;
        align-items: center;
        margin-right: 20px;
    }
    .title {
        font-size: 30px;
        margin-left: 20px;
    }
    .nav {
        padding: 0;
        margin: 0;
        overflow-y: auto;
        border-right: 1px solid;
    }
    .content {
        padding: 0;
        margin: 0; 
        overflow-y: auto; /* Enable vertical scrolling when content overflows */
        /* height: calc(100vh - 50px);  */
    }
    .routerView {
        width: 100%;
        height: 100%;
        padding: 0;
        margin: 0;
    }
</style>