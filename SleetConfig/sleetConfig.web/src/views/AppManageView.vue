<script setup lang="ts">
    import { onMounted, ref } from 'vue';
    import * as Api from '@/utils/ApiRequest'
    import type * as DataModels from '@/models/Data'
    import * as FeedbackHelper from '@/utils/FeedbackHelper'
    import AppUpdateDialog from '@/components/AppUpdateDialog.vue';

    const _updateDialog = ref<InstanceType<typeof AppUpdateDialog> | null>(null)
    const _selectAppInfo = ref<DataModels.App | null>(null)

    const _appList = ref<DataModels.App[]>([])

    const HandleCurrentChange = (app: DataModels.App | null) => {
        _selectAppInfo.value = app
    }

    const RefereshData = async () => {
        const rr = await Api.GetApps({
        })
        if(rr.IsSuccess)
        {
            FeedbackHelper.ShowSuccessMessage("获取数据成功")
            _appList.value = rr.Result
        }
    }
    const NewApp = () => {
        if(_updateDialog.value){
            _updateDialog.value.OpenAndInitData(true, null)
        }
    }
    const AlterApp = () => {
        if(_selectAppInfo.value == null){
            FeedbackHelper.ShowErrorMessageBox("请选择修改的应用")
            return
        }
        if(_updateDialog.value){
            _updateDialog.value.OpenAndInitData(true, _selectAppInfo.value)
        }
    }
    const DeleteApp = async () => {
        if(_selectAppInfo.value == null){
            FeedbackHelper.ShowErrorMessageBox("请选择修改的应用")
            return
        }
        const appId = _selectAppInfo.value.AppId;
        const rr = await Api.DeleteApp({
            AppId: appId
        });
        if(rr.IsSuccess) {
            const index = _appList.value.findIndex(p => p.AppId == appId);
            if(index >= 0){
                _appList.value.splice(index, 1)
            }
        }
    }

    const HandelSaveApp = (isNew: boolean, appinfo: DataModels.App) => {
        if(isNew) {
            _appList.value.push(appinfo)
        }
        else {
            const index = _appList.value.findIndex(p => p.AppId == appinfo.AppId);
            if(index >= 0){
                _appList.value[index] = appinfo
            }
        }
    }

    onMounted(async ()=>{
        await RefereshData()
    })
</script>

<template>
    <div class='main'>
        <AppUpdateDialog ref="_updateDialog" @SaveApp="HandelSaveApp"></AppUpdateDialog>
        <div class="header">
            <el-button class="headerBtn" @click="RefereshData">刷新</el-button>
            <el-button class="headerBtn" @click="NewApp">添加应用</el-button>
            <el-button class="headerBtn" @click="AlterApp">修改应用</el-button>
            <el-button class="headerBtn" @click="DeleteApp">删除应用</el-button>
        </div>
        <div class="content">
            <el-table :data="_appList" highlight-current-row @current-change="HandleCurrentChange" border>
                <el-table-column type="index" width="80px"></el-table-column>
                <el-table-column label="AppId" prop="AppId" width="100"></el-table-column>
                <el-table-column label="应用名称" prop="AppName"></el-table-column>
            </el-table>
        </div>
    </div>
</template>

<style scoped>
    .main {
        display: grid;
        grid-template-columns: auto;
        grid-template-rows: 50px auto;
        width: 100%;
        height: 100%;
        padding: 0;
        margin: 0;
    }
    .header {
        display: flex;
        align-items: center;
    }
    .headerBtn {
        width: 100px;
    }
    .content {
        display: block;
        overflow-y: auto;
    }
</style>