<script setup lang="ts">
    import { ref } from 'vue';
    import * as DataModels from '@/models/Data'
    import * as Api from '@/utils/ApiRequest'

    const _emits = defineEmits<{
        SaveNamespaceEvent: [boolean, DataModels.AppNameSpace]
    }>()
    function TriggerSaveNamespaceEvent(isNew:boolean, namespaceInfo: DataModels.AppNameSpace){
        _emits('SaveNamespaceEvent', isNew, namespaceInfo)
    }

    const _isVisible = ref(false)
    const _title = ref('')

    const _appId = ref<number | null>(null)
    const _isVisibleNsId = ref(false)
    const _nsId = ref<number | null>(null)
    const _nsName = ref('')
    const _isVisibleInherit = ref(false)
    const _inheritNsList = ref<DataModels.AppNameSpace[]>([])
    const _inheritNsId = ref<number | null>(null)

    async function OpenAndInitDataForPublic(namespaceInfo: DataModels.AppNameSpace | null){
        _isVisible.value = true
       if(namespaceInfo == null){
            _title.value = '新增公共命名空间'
            _appId.value = null
            _isVisibleNsId.value = false
            _nsId.value = null
            _nsName.value = ''
            _isVisibleInherit.value = false
            _inheritNsList.value = []
            _inheritNsId.value = null
        }
        else{
            _title.value = '修改公共命名空间'
            _appId.value = null
            _isVisibleNsId.value = true
            _nsId.value = namespaceInfo.NsId
            _nsName.value = namespaceInfo.NsName
            _isVisibleInherit.value = false
            _inheritNsList.value = []
            _inheritNsId.value = null
        }
    }
    async function OpenAndInitDataForApp(appId: number, namespaceInfo: DataModels.AppNameSpace | null){
        const rrGetPublicNamespaces = await Api.GetPublicNameSpaces({  
        })
        if(!rrGetPublicNamespaces.IsSuccess){
            return
        }
        _inheritNsList.value = rrGetPublicNamespaces.Result

        _isVisible.value = true
        _appId.value = appId
       if(namespaceInfo == null){
            _title.value = '新增命名空间'
            _isVisibleNsId.value = false
            _nsId.value = null
            _nsName.value = ''
            _isVisibleInherit.value = true
            _inheritNsId.value = null
        }
        else{
            _title.value = '修改命名空间'
            _isVisibleNsId.value = true
            _nsId.value = namespaceInfo.NsId
            _nsName.value = namespaceInfo.NsName
            _isVisibleInherit.value = true
            _inheritNsId.value = namespaceInfo.InheritNsId
        }
    }

    const SaveNamespace = async () => {
        if(_appId.value == null){
            await SaveNamespaceForPublic()
        }
        else{
            await SaveNamespaceForApp()
        }
    }
    async function SaveNamespaceForPublic(){
        if(_nsId.value == null){//新增
            const rr = await Api.NewPublicNameSpace({
                NsName: _nsName.value
            })
            if(rr.IsSuccess){
                TriggerSaveNamespaceEvent(true, rr.Result)
                Close()
            }
        }
        else{//修改
            const rr = await Api.AlterNameSpace({
                NsId: _nsId.value,
                NsName: _nsName.value,
            })
            if(rr.IsSuccess){
                TriggerSaveNamespaceEvent(false, rr.Result)
                Close()
            }
        }
    }
    async function SaveNamespaceForApp(){
        if(_nsId.value == null){//新增
            const rr = await Api.NewAppNameSpace({
                AppId: _appId.value!,
                NsName: _nsName.value,
                InheritNsId: _inheritNsId.value
            })
            if(rr.IsSuccess){
                TriggerSaveNamespaceEvent(true, rr.Result)
                Close()
            }
        }
        else{//修改
            const rr = await Api.AlterNameSpace({
                NsId: _nsId.value,
                NsName: _nsName.value,
                InheritNsId: _inheritNsId.value
            })
            if(rr.IsSuccess){
                TriggerSaveNamespaceEvent(false, rr.Result)
                Close()
            }
        }
    }

    const Close = () => {
        _isVisible.value = false
    }

    defineExpose({
        OpenAndInitDataForPublic,
        OpenAndInitDataForApp
    })
</script>

<template>
    <el-dialog v-model="_isVisible" :title="_title" width="800px" height="600px"  @close="Close" align-center>
        <el-form label-width="200px" label-position="left" size="large">
            <el-form-item label="命名空间ID" v-show="_isVisibleNsId">
                <el-input v-model="_nsId" disabled></el-input>
            </el-form-item>
            <el-form-item label="名称">
                <el-input v-model="_nsName"></el-input>
            </el-form-item>
            <el-form-item label="继承于" v-show="_isVisibleInherit">
                <el-select v-model="_inheritNsId" clearable>
                    <el-option v-for="item in _inheritNsList" :key="item.NsId" :label="item.NsName" :value="item.NsId">
                    </el-option>
                </el-select>
            </el-form-item>
            <el-form-item>
                <el-button @click="SaveNamespace">保存</el-button>
                <el-button @click="Close">关闭</el-button>
            </el-form-item>
        </el-form>
    </el-dialog>
</template>

<style lang="css" scoped>
</style>