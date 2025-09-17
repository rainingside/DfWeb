<script setup lang="ts">
    import { ref } from 'vue'
    import type {ElTable} from 'element-plus'
    import * as DataModels from '@/models/Data'
    import * as Api from '@/utils/ApiRequest'
    import * as FeedbackHelper from '@/utils/FeedbackHelper'
    import NamespaceUpdateDialog from '@/components/NamespaceUpdateDialog.vue';
    
    const _emits = defineEmits<{
        SelectNamespaceChangedEvent: [DataModels.AppNameSpace | null]
    }>()
    function TriggerSelectNamespaceChangedEvent(){
        _emits('SelectNamespaceChangedEvent', _selectNamespace.value)
    }

    const _updateDialog = ref<InstanceType<typeof NamespaceUpdateDialog> | null>(null)
    const _appInfo = ref<DataModels.App | null>(null)
    const _appName = ref('')
    const _namespaceTable = ref<InstanceType<typeof ElTable> | null>(null)
    const _namespaceList = ref<DataModels.AppNameSpace[]>([])
    const _selectNamespace = ref<DataModels.AppNameSpace | null>(null)
    const _isVisibleInherit = ref(false)

    const HandleSelectNamespace = (namespaceInfo: DataModels.AppNameSpace | null) => {
        _selectNamespace.value = namespaceInfo
        TriggerSelectNamespaceChangedEvent()
    }

    async function InitData(appInfo: DataModels.App | null){
        if(appInfo == null){
            await InitDataForPublic()
        }
        else{
            await InitDataForApp(appInfo)
        }
    }
    async function InitDataForPublic(){
        _appInfo.value = null
        _appName.value = '公共命名空间'
        _isVisibleInherit.value = false
        const rr = await Api.GetPublicNameSpaces({
        })
        if(rr.IsSuccess) {
            _namespaceList.value = rr.Result
            SelectFirstRow()
        }
    }
    async function InitDataForApp(appInfo: DataModels.App) {
        _appInfo.value = appInfo
        _appName.value = appInfo.AppName
        _isVisibleInherit.value = true
        const rr = await Api.GetAppNameSpaces({
            AppId: appInfo.AppId
        })
        if(rr.IsSuccess) {
            _namespaceList.value = rr.Result
            SelectFirstRow()
        }
    }

    const SelectFirstRow = () => {
        const firstRow = _namespaceList.value[0]
        if(firstRow != null){
            _namespaceTable.value?.setCurrentRow(firstRow)
        }
    }

    const RefereshData = async () => {
       if(_appInfo.value == null){
            await RefereshDataForPublic()
       }
       else{
            await RefereshDataForApp(_appInfo.value)
       }
    }
    const RefereshDataForPublic = async () => {
        const rr = await Api.GetPublicNameSpaces({

        })
        if(rr.IsSuccess){
            _namespaceList.value = rr.Result
            SelectFirstRow()
        }
    }
    const RefereshDataForApp = async (appInfo: DataModels.App) => {
        const rr = await Api.GetAppNameSpaces({
            AppId: appInfo.AppId
        })
        if(rr.IsSuccess){
            _namespaceList.value = rr.Result
            SelectFirstRow()
        }
    }
    const NewNamespace = () => {
        if(_appInfo.value == null){
            _updateDialog.value?.OpenAndInitDataForPublic(null)
        }
        else{
            _updateDialog.value?.OpenAndInitDataForApp(_appInfo.value.AppId, null)
        }
    }
    const AlterNamespace = () => {
        if(_selectNamespace.value == null){
            FeedbackHelper.ShowErrorMessageBox('请选择命名空间')
            return
        }
        if(_appInfo.value == null){
            _updateDialog.value?.OpenAndInitDataForPublic(_selectNamespace.value)
        }
        else{
            _updateDialog.value?.OpenAndInitDataForApp(_appInfo.value.AppId, _selectNamespace.value)
        }
    }
    const DeleteNamespace = async () => {
        if(_selectNamespace.value == null){
            FeedbackHelper.ShowErrorMessageBox('请选择命名空间')
            return
        }
        const nsId = _selectNamespace.value.NsId
        const rr = await Api.DeleteNameSpace({
            NsId: nsId
        })
        if(rr.IsSuccess){
            const index = _namespaceList.value.findIndex(p => p.NsId == nsId);
            if(index >= 0){
                _namespaceList.value.splice(index, 1)
            }
        }
    }

    const SaveNamespaceEvent = async (isNew: boolean, namespaceInfo: DataModels.AppNameSpace) => {
        if(isNew){
            _namespaceList.value.push(namespaceInfo);
        }
        else{
            const index = _namespaceList.value.findIndex(p => p.NsId == namespaceInfo.NsId);
            if(index >= 0){
                _namespaceList.value[index] = namespaceInfo
            }
        }
        _namespaceTable.value?.setCurrentRow(namespaceInfo)
    }

    defineExpose({
        InitData
    })
</script>

<template>
    <NamespaceUpdateDialog ref="_updateDialog" @SaveNamespaceEvent="SaveNamespaceEvent"></NamespaceUpdateDialog>
    <div class="main">
        <div class="currentNamespace">
            <el-text class="appName">{{ _appName }}</el-text>
        </div>
        <div class="header">
            <el-button class="headerBtn" @click="RefereshData">刷新</el-button>
            <el-button class="headerBtn" @click="NewNamespace">添加</el-button>
            <el-button class="headerBtn" @click="AlterNamespace">修改</el-button>
            <el-button class="headerBtn" @click="DeleteNamespace">删除</el-button>
        </div>
        <div class="content">
            <el-table ref="_namespaceTable" :data="_namespaceList" highlight-current-row @current-change="HandleSelectNamespace" empty-text="" border>
                <el-table-column label="名称" prop="NsName" fixed></el-table-column>
                <el-table-column label="继承于" prop="InheritNsName" v-if="_isVisibleInherit"></el-table-column>
            </el-table>
        </div>
    </div>
</template>

<style scoped>
    .main {
        display: grid;
        grid-template-rows: 50px 50px auto;
        grid-template-columns: auto;
        height: 100%;
        width: 100%;
        padding: 0;
        margin: 0;
    }
    .currentNamespace {
        display: flex;
        align-items: center;
    }
    .appName {
        font-size: 30px;
    }
    .header {
        display: flex;
        align-items: center;
    }
    .content {
        display: block;
        overflow-y: auto;
    }
</style>