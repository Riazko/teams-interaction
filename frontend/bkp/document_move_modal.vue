<template>
    <div>

        <div class="document__back" v-if="currentFolder && currentFolder.id !== null" @click="goBack">
            <font-awesome-icon icon="long-arrow-alt-left" class="document__back-icon" /> {{ currentFolder.title }}
        </div>
        <div class="row">
            <div class="card-wrapper col-xl-12">
                <button @click="createFolder" class="col-xl-12 document__new-folder">
                    <font-awesome-icon icon="plus" /> Создать папку
                </button>
            </div>
            <div class="card-wrapper col-xl-12" v-for="document in currentDocuments" :key="'move-document_' + document.id" v-show="!selectedFolder(document.id)">
                <div class="document card mb-xs">
                    <div @click="lvl = document.id" class="document__header">
                        <template v-if="document.is_dir">
                          <font-awesome-icon icon="folder" :class="'document__icon document__icon_' + (document.dir_type || 'folder')" />
                          <svg v-if="['result', 'total'].includes(document.dir_type)" class="document__sync" width="19" height="14" viewBox="0 0 19 14" fill="none" xmlns="http://www.w3.org/2000/svg">
                            <path d="M15.1503 5.516C14.9854 2.443 12.4491 0 9.33333 0C6.21756 0 3.68122 2.443 3.51633 5.516C1.51744 5.87611 0 7.62067 0 9.72222C0 12.0843 1.91567 14 4.27778 14H14.3889C16.751 14 18.6667 12.0843 18.6667 9.72222C18.6667 7.62067 17.1492 5.87611 15.1503 5.516ZM5.44444 8.36111H6.41667C6.41667 6.75033 7.72333 5.44444 9.33333 5.44444C10.1088 5.44444 10.8134 5.75011 11.3353 6.244L10.6859 6.96733C10.3359 6.62667 9.85833 6.41667 9.33333 6.41667C8.26155 6.41667 7.38889 7.28856 7.38889 8.36111H8.36111L6.91522 9.97111L5.44444 8.36111ZM12.25 8.36111C12.25 9.97189 10.9433 11.2778 9.33333 11.2778C8.55789 11.2778 7.85322 10.9721 7.33133 10.4782L7.98078 9.75489C8.33078 10.0948 8.80756 10.3056 9.33333 10.3056C10.4051 10.3056 11.2778 9.43367 11.2778 8.36111H10.3056L11.7514 6.75111L13.2222 8.36111H12.25Z" fill="white"/>
                          </svg>
                        </template>
                        <input v-show="document.is_dir && document.edit" type="text" class="document__title-input" :ref="'move-document__' + document.id" placeholder="Новая папка" v-model="document.title" @blur="blurRenameFolder(document)" />
                        <span v-show="!document.is_dir || !document.edit" class="document__title">{{ document.title }}</span>
                    </div>
                </div>
            </div>
        </div>
        <footer>
            <button type="button" class="btn btn-primary" @click="moveFiles">
                <font-awesome-icon icon="folder" /> Скопировать
            </button>
            <button class="btn btn-default" @click="">Отмена</button>
        </footer>
    </div>
</template>

<script>
    import dateutils from '../../services/dateutils';

    export default {
        name: 'DocumentDelete',
        data () {
            return {
                documents: [],
                lvl: null,
                documentsBuild: []
            }
        },
        props: {
            project_id: [String, Number],
            dragItems: Array
        },
        mounted () {
            this.load()
        },
        computed: {
            currentFolder () {
                return this.documentsBuild.find(item => item.id === this.lvl)
            },
            currentDocuments () {
                const currentDocs = this.documentsBuild.filter(item => item.parent === this.lvl && item.is_dir)
                return currentDocs.sort((a, b) => !!a.fixed && !b.fixed)
            }
        },
        methods: {
            createFolder (e) {
                e.preventDefault()
                const newFolder = {
                    id: Math.round(Math.random() * 10000),
                    title: null,
                    parent: this.lvl,
                    is_dir: true,
                    edit: true,
                    newFolder: true,
                    checkbox: false
                }
                this.documentsBuild.unshift(newFolder)
                this.startEdit(newFolder)
            },
            startEdit (doc) {
                doc.edit = true
                this.$nextTick().then(() => {
                    const elemFocus = this.$refs['move-document__' + doc.id]
                    if (Array.isArray(elemFocus)) elemFocus[0].focus()
                })
            },

            blurRenameFolder (doc) {
                doc.edit = false
                
                if (!doc.title) {
                    const hasFolderFilter = this.documents.filter(item => item.title && item.title.indexOf('Новая папка') !== -1)
                    doc.title = 'Новая папка' + (hasFolderFilter && hasFolderFilter.length ? ' (' + (hasFolderFilter.length + 1) + ')' : '')
                }
                if (doc.newFolder) {
                    doc.newFolder = false
                    this.$axios.post(`/projects/${ this.project_id }/documents/`, {
                        is_dir: true,
                        title: doc.title,
                        parent: this.lvl
                    }).then(() => {
                        this.load()
                    }).catch(error => {
                        console.error(error)
                    })
                } else {
                    this.$axios.put(`/projects/${ this.project_id }/documents/${ doc.id }/`, doc).then(() => {
                        this.load()
                    }).catch(error => {
                        console.error(error)
                    })
                }
            },
            buildFS () {
                const docsTmp = [
                    // {
                    //     id: 'DLSM',
                    //     parent: null,
                    //     title: 'Итоги проекта',
                    //     is_dir: true,
                    //     fixed: true,
                    // },
                    ...this.documents,
                ]
                this.documentsBuild = docsTmp
            },
            async load () {
                const formatDate = function (value) {
                    return dateutils.formatIsoDateTime(value, 'YYYY.MM.DD');
                };
                try {
                    const documents = await this.$axios.get(`/projects/${ this.project_id }/documents/`)
                    const iterations = await this.$axios.get(`/projects/${ this.project_id }/iterations/`)
                    const tmpDocs = documents.data.items.map(item => {
                        item.edit = false
                        if (!item.fixed) item.checkbox = false
                        return item
                    })
                    this.documents = [
                      {
                        id: 'DLSM',
                        parent: null,
                        title: 'Итоги проекта',
                        is_dir: true,
                        dir_type: 'total',
                        fixed: true,
                      }
                    ]
                    const iterationsDocuments = []
                    iterations.data.items.forEach(item => {
                      iterationsDocuments.push(
                        {
                          id: 'iteration_' + item.id,
                          comments: item.comments,
                          parent: null,
                          title: `Результаты итерации "${ item.title }" ${ formatDate(item.date_begin) } - ${ formatDate(item.date_end) }`,
                          publishable: item.publishable,
                          published: item.published,
                          publish_comment: item.publish_comment,
                          iteration_id: item.id,
                          is_dir: true,
                          dir_type: 'result',
                          fixed: true
                        }, {
                          id: 'work_' + item.id,
                          comments: null,
                          parent: null,
                          title: `Приложения итерации "${ item.title }" ${ formatDate(item.date_begin) } - ${ formatDate(item.date_end) }`,
                          publishable: item.publishable,
                          published: item.published,
                          publish_comment: item.publish_comment,
                          iteration_id: item.id,
                          is_dir: true,
                          dir_type: 'work',
                          fixed: true
                        }
                      )
                    })
                    this.documents = this.documents.concat(iterationsDocuments)
                    // this.documents = this.documents.concat(iterations.data.items.map(item => {
                    //   return {
                    //     id: 'iteration_' + item.id,
                    //     parent: null,
                    //     title: 'Результаты итерации "' + item.title + '"',
                    //     is_dir: true,
                    //     fixed: true
                    //   }
                    // }))
                    this.documents = this.documents.concat(tmpDocs)
                    this.buildFS()
                } catch (error) {
                    console.log(error)
                    this.$toastr.error('Не удалось получить данные');
                }
            },

            goBack () {
                if (this.lvl !== 0 && this.currentFolder) {
                    this.lvl = this.currentFolder.parent
                }
            },
            selectedFolder (docId) {
                return this.dragItems.some(item => item.id === docId)
            },
            moveFiles () {
                this.$axios.post(`/projects/${ this.project_id }/documents/copy/`, {
                    files: this.dragItems.map(item => [item.id, item.type]),
                    target: this.lvl
                }).then(() => {
                    this.$toastr.success('Перемещение успешно')
                }).catch(error => {
                    this.$toastr.error('Не удалось переместить')
                    console.error(error)
                })
            }
        }
    }
</script>

<style scoped>
    .card {
        min-height: 40px;
    }
    .document:hover .document__header {
        outline: 2px solid #26B4FF;
    }
    .document__new-folder {
        border: 2px solid #26B4FF;
        display: block;
        margin-bottom: 10px;
        height: 40px;
        line-height: 38px;
        text-align: center;
        color: #26B4FF;
        font-weight: 500;
        background: #fff;
        cursor: pointer;
    }
    .document__new-folder:hover {
        color: #1893d4;
        border: 2px solid #1893d4;
        
    }
    .document__header {
        position: relative;
        display: inline-block;
        vertical-align: middle;
        cursor: pointer;
        padding: .875rem 1.5rem;
        flex: 1 0 0;
    }
    .document__back {
        font-size: 14px;
        margin: 20px 0;
        font-weight: bold;
        cursor: pointer;
    }
    .document__back:hover {
        color: #000;
    }
    .document__back-icon {
        margin-right: 8px;
    }
    .document__checkbox {
        margin-right: 16px;
        width: 16px;
        height: 16px;
        cursor: pointer;
    }
    .document__icon {
        margin-right: 16px;
        font-size: 40px;
        display: inline-block;
        vertical-align: middle;
    }
    .document__icon_folder {
        color: #FACB23;
    }
    .document__icon_work {
        color: #F99B45;
    }
    .document__icon_result {
        color: #059ECB;
    }
    .document__icon_total {
        color: #4AB88D;
    }
    .document__sync {
      position: absolute;
      left: 34px;
      top: 29px;
    }
    .document__title {
        color: #545155;
        display: inline-block;
        vertical-align: middle;
    }
    .document__title-input {
        width: 300px;
    }
</style>
