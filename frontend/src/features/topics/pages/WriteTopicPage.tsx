import Alert from '@mui/material/Alert'
import Button from '@mui/material/Button'
import Tab from '@mui/material/Tab'
import Tabs from '@mui/material/Tabs'
import ToggleButton from '@mui/material/ToggleButton'
import ToggleButtonGroup from '@mui/material/ToggleButtonGroup'
import { useParams, useSearchParams } from 'react-router-dom'
import { toDisplayMediaHtml } from '../../../shared/api/media'
import { RichHtml } from '../../../shared/components/RichHtml'
import { AsyncStatePanel } from '../../../shared/feedback/AsyncStatePanel'
import { ProfanityNotice } from '../../moderation/components/ProfanityNotice'
import { TopicCreatedPanel } from '../components/TopicCreatedPanel'
import { TopicEditorField } from '../components/TopicEditorField'
import { SimilarQuestions } from '../components/SimilarQuestions'
import { TopicMetadataFields, TopicTitleField } from '../components/TopicMetadataFields'
import { WritingTips } from '../components/WritingTips'
import { useTopicEditor, type TopicEditorOptions } from '../hooks/useTopicEditor'
import { useWriteTopicForm } from '../hooks/useWriteTopicForm'
import type { TopicType } from '../types/topics'
import { formatDraftTime } from '../utils/draftStatus'
import { hasPreviewContent } from '../utils/previewContent'
import { useTranslation } from 'react-i18next'

export const WriteTopicPage = () => {
  const { id } = useParams()
  const [searchParams] = useSearchParams()
  const requestedType = searchParams.get('type') === 'question' ? 'question' : 'article'

  return <WriteTopicForm id={id} key={id ? `edit-${id}` : `create-${requestedType}`} requestedType={requestedType} />
}

// Shows "loading" (or the error) until the form has everything it needs, then the editor.
const WriteTopicForm = ({ id, requestedType }: { id?: string; requestedType: TopicType }) => {
  const { t } = useTranslation('topics')
  const form = useWriteTopicForm(id)

  if (!form.editor) {
    return (
      <main className="main-area" id="main-content">
        <div className="write-page">
          <h1 className="sr-only">{form.isEditing ? t('write.editTitle') : t('write.createTitle')}</h1>
          <AsyncStatePanel error={form.error} isLoading={!form.error} loadingText={t('write.loading')} onRetry={form.retry} />
        </div>
      </main>
    )
  }

  return <WriteTopicEditor {...form.editor} requestedType={requestedType} />
}

const WriteTopicEditor = (options: TopicEditorOptions) => {
  const { t } = useTranslation('topics')
  const editor = useTopicEditor(options)
  const { fields, preview, draft } = editor
  const isBusy = editor.isSubmitting || editor.isMediaUploading

  if (editor.createdTopic) {
    return (
      <TopicCreatedPanel
        actionLabel={editor.isEditing ? t('created.backToMine') : t('created.writeAnother')}
        onReset={editor.afterSaved}
        topic={editor.createdTopic}
      />
    )
  }

  return (
    <main className="main-area" id="main-content">
      <div className="write-page">
        <h1 className="sr-only">{editor.isEditing ? t('write.editTitle') : t('write.createTitle')}</h1>
        <form onSubmit={editor.saveAsDraft}>
          <div className="write-toolbar">
            <ToggleButtonGroup
              aria-label={t('own.typeLabel')}
              disabled={editor.isEditing}
              exclusive
              onChange={(_, value: TopicType | null) => value && fields.setType(value)}
              size="small"
              value={fields.type}
            >
              <ToggleButton value="article">{t('types.article')}</ToggleButton>
              <ToggleButton value="question">{t('types.question')}</ToggleButton>
            </ToggleButtonGroup>
            <div className="write-toolbar__actions">
              <span aria-live="polite" className="write-draft-status" role="status">{draft.statusText}</span>
              <Button disabled={isBusy} type="submit" variant="outlined">
                {editor.isMediaUploading ? t('write.uploadingFiles') : t('write.saveDraft')}
              </Button>
              <Button disabled={isBusy} loading={editor.isSubmitting} onClick={editor.publish} type="button" variant="contained">
                {t('write.publish')}
              </Button>
            </div>
          </div>

          {draft.pendingDraft && (
            <Alert
              action={(
                <>
                  <Button color="inherit" onClick={draft.restore} size="small" type="button">{t('write.restore')}</Button>
                  <Button color="inherit" onClick={draft.discard} size="small" type="button">{t('write.discardDraft')}</Button>
                </>
              )}
              severity="info"
              sx={{ mb: 2 }}
            >
              {t('write.pendingDraft', { time: formatDraftTime(draft.pendingDraft.updatedAtUtc, true) })}
            </Alert>
          )}

          {editor.submitError && <p className="write-error" role="alert">{editor.submitError}</p>}

          <div className="write-layout">
            <div className="write-main">
              <ProfanityNotice result={editor.contentCheckResult} />

              <Tabs
                aria-label={t('write.modeLabel')}
                onChange={(_, value: 'edit' | 'preview') => preview.setIsOpen(value === 'preview')}
                sx={{ borderBottom: 1, borderColor: 'divider' }}
                value={preview.isOpen ? 'preview' : 'edit'}
              >
                <Tab aria-controls="write-edit-panel" id="write-tab-edit" label={t('write.editTab')} value="edit" />
                <Tab aria-controls="write-preview-panel" id="write-tab-preview" label={t('write.previewTab')} value="preview" />
              </Tabs>

              {/* The editor is only hidden, not removed, while the preview is open: it keeps what was typed and the
                  files that are still uploading. */}
              <div aria-labelledby="write-tab-edit" className="write-panel" hidden={preview.isOpen} id="write-edit-panel" role="tabpanel">
                <TopicTitleField error={editor.errors.title?.[0]} onTitleChange={fields.setTitle} title={fields.title} />
                {fields.type === 'question' && !editor.isEditing && <SimilarQuestions title={fields.title} />}
                <TopicEditorField
                  error={editor.errors.bodyHtml?.[0] || editor.errors.mediaIds?.[0]}
                  initialMedia={fields.media}
                  key={editor.editorKey}
                  onChange={fields.setBodyHtml}
                  onMediaChange={fields.setMedia}
                  onUploadStateChange={editor.setIsMediaUploading}
                  value={fields.bodyHtml}
                />
                {/* Chỉ một dòng luôn hiện; chi tiết mở khi cần. Vượt giới hạn thì trình soạn thảo và API báo đúng lúc. */}
                <details className="write-note">
                  <summary>{t('write.limits')}<span className="write-note__more">{t('write.rulesLink')}</span></summary>
                  <ul>
                    <li>{t('write.rules.formats')}</li>
                    <li>{t('write.rules.quality')}</li>
                    <li>{t('write.rules.review')}</li>
                    <li>{t('write.rules.newAccounts')}</li>
                  </ul>
                </details>
              </div>

              {preview.isOpen && (
                <div aria-labelledby="write-tab-preview" className="write-panel" id="write-preview-panel" role="tabpanel">
                  <p className="write-note">{t('write.previewNote')}</p>
                  <h2 className="write-preview__title">{preview.title.trim() || t('write.untitled')}</h2>
                  {preview.summary.trim() && <p className="write-preview__summary">{preview.summary.trim()}</p>}
                  {hasPreviewContent(fields.bodyHtml) ? (
                    <RichHtml className="reading-content write-preview" html={toDisplayMediaHtml(preview.bodyHtml)} />
                  ) : (
                    <p className="write-note">{t('write.previewEmpty')}</p>
                  )}
                </div>
              )}
            </div>
            <div className="write-side">
              <section aria-label={t('write.settingsLabel')} className="surface-card write-settings">
                <h2>{t('write.settings')}</h2>
                <TopicMetadataFields
                  categories={options.categories}
                  categoryId={fields.categoryId}
                  errors={editor.errors}
                  onCategoryChange={fields.setCategoryId}
                  onSummaryChange={fields.setSummary}
                  onTagIdsChange={fields.setTagIds}
                  summary={fields.summary}
                  tagIds={fields.tagIds}
                  tags={options.tags}
                />
              </section>
              <WritingTips type={fields.type} />
            </div>
          </div>
        </form>
      </div>
    </main>
  )
}
