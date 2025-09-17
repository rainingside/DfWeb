<script setup lang="ts">
    import { ref } from 'vue';
    import type * as DataModels from '@/models/Data'
    import * as Api from '@/utils/ApiRequest'
    import KvUpdateDialog from './KvUpdateDialog.vue';
    import * as FeedbackHelper from '@/utils/FeedbackHelper';
    import type { ElTable } from 'element-plus';


    const _updateDialog = ref<InstanceType<typeof KvUpdateDialog> | null>(null)
    const _namespaceInfo = ref<DataModels.AppNameSpace | null>()
    const _kvTable = ref<InstanceType<typeof ElTable> | null>(null)
    const _kvList = ref<DataModels.AppKv[]>([])
    const _selectKv = ref<DataModels.AppKv | null>(null)

    async function InitData(namespaceInfo: DataModels.AppNameSpace | null){
        _namespaceInfo.value = namespaceInfo
        await RefereshData()
    }

    const SelectFirstRow = () => {
        const firstRow = _kvList.value[0]
        if(firstRow != null){
            _kvTable.value?.setCurrentRow(firstRow)
        }
    }

    const HandleCurrentChange = async (kvInfo: DataModels.AppKv | null) => {
        _selectKv.value = kvInfo
    }

    const RefereshData = async () => {
        if(_namespaceInfo.value == null){
            _kvList.value = []
            _selectKv.value = null
            return
        }
        if(_namespaceInfo.value.AppId == null){
            const rr = await Api.GetPublicNameSpaceKvs({
                NsId: _namespaceInfo.value?.NsId
            })
            if(rr.IsSuccess){
                _kvList.value = rr.Result
                SelectFirstRow()
            }
        }
        else{
            const rr = await Api.GetAppKvs({
                AppId: _namespaceInfo.value.AppId,
                NsId: _namespaceInfo.value?.NsId
            })
            if(rr.IsSuccess){
                _kvList.value = rr.Result
                SelectFirstRow()
            }
        }
    }
    const NewKv = () => {
        _updateDialog.value?.OpenAndInitData(_namespaceInfo.value!.NsId, null)
    }
    const AlterKv = () => {
        if(_selectKv.value == null){
            FeedbackHelper.ShowErrorMessageBox('请选择配置')
            return
        }
        _updateDialog.value?.OpenAndInitData(_namespaceInfo.value!.NsId, _selectKv.value)
    }
    const DeleteKv = async () => {
        if(_selectKv.value == null){
            FeedbackHelper.ShowErrorMessageBox('请选择配置')
            return
        }
        const nsId = _namespaceInfo.value!.NsId
        const kvId = _selectKv.value.KvId
        const rr = await Api.DeleteKv({
            NsId: nsId,
            KvId: kvId
        })
        if(rr.IsSuccess){
            const index = _kvList.value.findIndex(p => p.KvId == kvId);
            if(index >= 0){
                _kvList.value.splice(index, 1)
            }
        }
    }
    
    const SaveKvEvent = (isNew: boolean, kvInfo: DataModels.AppKv) => {
        if(isNew){
            _kvList.value.push(kvInfo)
        }
        else{
            const index = _kvList.value.findIndex(p => p.KvId == kvInfo.KvId);
            if(index >= 0){
                _kvList.value[index] = kvInfo
            }
        }
        _kvTable.value?.setCurrentRow(kvInfo)
    }

    defineExpose({
        InitData
    })
</script>

<template>
    <KvUpdateDialog ref="_updateDialog" @SaveKvEvent="SaveKvEvent"></KvUpdateDialog>
    <div class="main">
        <div class="header">
            <el-button class="headerBtn" @click="RefereshData">刷新配置</el-button>
            <el-button class="headerBtn" @click="NewKv">添加配置</el-button>
            <el-button class="headerBtn" @click="AlterKv">修改配置</el-button>
            <el-button class="headerBtn" @click="DeleteKv">删除配置</el-button>
        </div>
        <div class="content">
            <el-table ref="_kvTable" :data="_kvList" highlight-current-row @current-change="HandleCurrentChange" empty-text="" border>
                <el-table-column label="Key" prop="Key"></el-table-column>
                <el-table-column label="Value" prop="Value"></el-table-column>
                <el-table-column label="备注" prop="Remarks"></el-table-column>
            </el-table>
        </div>
    </div>
</template>

<style lang="css" scoped>
    .main {
        display: grid;
        grid-template-rows: 50px auto;
        grid-template-columns: auto;
        width: 100%;
        height: 100%;
        padding: 0;
        margin: 0;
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