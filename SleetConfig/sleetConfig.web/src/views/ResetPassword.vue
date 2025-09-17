<script setup lang="ts">
    import { ref } from 'vue';
    import * as Api from '@/utils/ApiRequest';
    import { UserStore } from '@/stores/UserStore';
    import * as CryptoHelper from '@/utils/CryptoHelper'

    const _userStore = UserStore();

    const _oldPassword = ref('')
    const _newPassword = ref('')
    const ResetPassword = async () => {
        const oldPwdHash = CryptoHelper.Sha256Hash(_oldPassword.value)
        const newPwdHash = CryptoHelper.Sha256Hash(_newPassword.value)
        const rrReset = await Api.ResetPassword({
            OldPassword: oldPwdHash,
            NewPassword: newPwdHash
        });
        if(rrReset.IsSuccess)
        {
            _userStore.Logout();
        }
    }
</script>

<template>
    <div class="main">
        <el-form label-width="100px" label-position="left" size="large">
            <el-form-item label="旧密码">
                <el-input class="input" v-model="_oldPassword" type="password" show-password></el-input>
            </el-form-item>
            <el-form-item label="新密码">
                <el-input class="input" v-model="_newPassword" type="password" show-password></el-input>
            </el-form-item>
            <el-form-item>
                <el-button @click="ResetPassword" style="width: 100px;">重置</el-button>
            </el-form-item>
        </el-form>
    </div>
</template>

<style scoped>
    .main {
        display: flex;
        margin-top: 50px;
        margin-left: 50px;
    }
    .input {
        width: 300px;
    }
</style>