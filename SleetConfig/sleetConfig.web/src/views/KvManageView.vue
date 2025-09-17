<script setup lang="ts">
    import AppSelectDialog from '@/components/AppSelectDialog.vue';
    import { onMounted, ref } from 'vue';
    import * as DataModels from '@/models/Data'
    import KvManage from '@/components/KvManage.vue';
    import NamespaceManage from '@/components/NamespaceManage.vue';

    const _appSelectDialog = ref<InstanceType<typeof AppSelectDialog> | null>(null)
    const _namespaceManage = ref<InstanceType<typeof NamespaceManage> | null>(null)
    const _kvManage = ref<InstanceType<typeof KvManage> | null>(null)
    const _selectApp = ref<DataModels.App | null>(null)

    const SelectPublicNamespace = async () => {
        _selectApp.value = null
        await _namespaceManage.value?.InitData(null)
    }
    const OpenAppSelectDialog = () => {
        _appSelectDialog.value?.OpenToSelectApp()
    }
    const SelectAppEvent = async (app: DataModels.App) => {
        _selectApp.value = app
        await _namespaceManage.value?.InitData(app)
    }

    const SelectNamespaceChangedEvent = async (namespaceInfo: DataModels.AppNameSpace | null) => {
        await _kvManage.value?.InitData(namespaceInfo)
    }
   
    onMounted(async () => {
        await SelectPublicNamespace()
    })
</script>

<template>
    <div class="main">
        <div class="leftHeader">
            <AppSelectDialog ref="_appSelectDialog" @SelectAppEvent="SelectAppEvent"></AppSelectDialog>
            <el-button class="selectApp" @click="SelectPublicNamespace">选择公共命名空间</el-button>
            <el-button class="selectApp" @click="OpenAppSelectDialog">选择应用</el-button>
        </div>
        <div class="leftContent">
            <NamespaceManage ref="_namespaceManage" @SelectNamespaceChangedEvent="SelectNamespaceChangedEvent"></NamespaceManage>
        </div>
        <div class="content">
            <KvManage ref="_kvManage"></KvManage>
        </div>
    </div>
</template>

<style scoped>
    .main {
        display: grid;
        grid-template-rows: 50px auto;
        grid-template-columns: 300px auto;
        height: 100%;
        width: 100%;
        padding: 0;
        margin: 0;
    }

    .leftHeader {
        grid-row: 1 / 2;
        grid-column: 1 / 2;
        display: flex;
        align-items: center;
    }
    .selectApp {
        width: 130px;
    }

    .leftContent {
        grid-row: 2 / 3;
        grid-column: 1 / 2;
        overflow-x: auto;
        overflow-y: auto;
    }

    .content {
        grid-row: 1 / 3;
        grid-column: 2 / 3;
        overflow-y: auto;
    }
</style>