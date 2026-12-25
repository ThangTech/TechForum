import Alert from '@mui/material/Alert'
import Box from '@mui/material/Box'
import Chip from '@mui/material/Chip'
import MuiLink from '@mui/material/Link'
import Stack from '@mui/material/Stack'
import Typography from '@mui/material/Typography'
import { Link } from 'react-router-dom'
import { RichHtml } from '../../../shared/components/RichHtml'
import { PageBreadcrumbs, type BreadcrumbItem } from '../../../shared/components/PageBreadcrumbs'
import { AsyncStatePanel } from '../../../shared/feedback/AsyncStatePanel'
import { TopicTypeBadge } from '../components/TopicTypeBadge'
import { topicTagChipSx } from '../utils/topicTagChipSx'
import { UserAvatar } from '../../members/components/UserAvatar'
import { ViewIcon } from '../../../shared/components/StatIcons'
import { appRoutes } from '../../../app/appRoutes'
import { AssistantPanel } from '../../assistant/components/AssistantPanel'
import { DiscussionSection } from '../../answers/components/DiscussionSection'
import { TopicActionRail } from '../../interactions/components/TopicActionRail'
import { ReadingTableOfContents } from '../components/ReadingTableOfContents'
import { RelatedTopics } from '../components/RelatedTopics'
import { AuthorCard } from '../components/AuthorCard'
import { RecommendedTopics } from '../components/RecommendedTopics'
import { usePageMeta } from '../../../shared/hooks/usePageMeta'
import { useTopicDetailPage } from '../hooks/useTopicDetailPage'
import { useState } from 'react'
import '../styles/topicReading.css'
import { useTranslation } from 'react-i18next'
import { formatDate } from '../../../shared/i18n/format'

const discussionId = 'discussion'

const formatDateTime = (value: string) => formatDate(value, { dateStyle: 'long', timeStyle: 'short' })

export const TopicDetailPage = () => {
  const { t } = useTranslation('topics')
  const { topic, assistant, readingContent, isLoading, error, notFoundTitle, retry, isTopicReady, isOwnTopic, pendingMediaCount, isAwaitingReview, wasUpdatedAfterPublication } =
    useTopicDetailPage()
  usePageMeta(topic?.title, topic?.summary)
  const [answerCount, setAnswerCount] = useState<number | null>(null)
  // Trang chủ › Bài viết (hoặc Hỏi đáp) › chuyên mục › tên bài; khi bài chưa tải xong chỉ có Trang chủ.
  const listRoute = topic?.type === 'question' ? appRoutes.questions : appRoutes.articles
  const breadcrumbs: BreadcrumbItem[] = topic
    ? [
        { label: t('detail.home'), to: appRoutes.home },
        { label: topic.type === 'question' ? t('detail.questions') : t('detail.articles'), to: listRoute },
        { label: topic.category.name, to: `${listRoute}?categoryId=${topic.category.id}` },
        { label: topic.title },
      ]
    : [{ label: t('detail.home'), to: appRoutes.home }]

  return (
    <main className="main-area" id="main-content">
      <div className="topic-reading-page">
        <PageBreadcrumbs items={breadcrumbs} />

        <Box sx={{ mt: 3 }}>
          <AsyncStatePanel
            error={error}
            isLoading={isLoading}
            loadingText={t('feed.loading')}
            notFoundTitle={notFoundTitle}
            onRetry={retry}
          />
        </Box>

        {isTopicReady && topic && readingContent && (
          <div className="topic-reading-layout">
            <div className="topic-reading-column">
              <ReadingTableOfContents headings={readingContent.headings} variant="mobile" />
              <article className="topic-reading-article">
                <Box component="header" sx={{ p: { xs: 3, sm: 4 }, borderBottom: 1, borderColor: 'divider' }}>
                  <Stack direction="row" sx={{ flexWrap: 'wrap', alignItems: 'center', gap: 1, fontSize: '0.75rem' }}>
                    <TopicTypeBadge type={topic.type} />
                    {topic.isPinned && <Typography color="primary" component="span" sx={{ fontSize: 'inherit', fontWeight: 600 }}>{t('detail.pinned')}</Typography>}
                    {topic.isDiscussionLocked && <Typography color="text.secondary" component="span" sx={{ fontSize: 'inherit', fontWeight: 600 }}>{t('summary.locked')}</Typography>}
                    {isOwnTopic && (
                      <MuiLink component={Link} sx={{ ml: 'auto', fontSize: 'inherit', fontWeight: 600 }} to={appRoutes.editTopic(topic.id)} underline="hover">{t('detail.edit')}</MuiLink>
                    )}
                  </Stack>
                  <Typography
                    component="h1"
                    sx={{
                      mt: 2,
                      color: 'var(--color-heading)',
                      fontSize: { xs: '1.875rem', sm: '2.25rem' },
                      fontWeight: 800,
                      lineHeight: 1.25,
                      letterSpacing: '-0.025em',
                    }}
                  >
                    {topic.title}
                  </Typography>
                  <Typography color="text.secondary" sx={{ mt: 2, lineHeight: '1.75rem' }}>{topic.summary}</Typography>
                  <Stack direction="row" sx={{ mt: 2.5, flexWrap: 'wrap', alignItems: 'center', columnGap: 1.5, rowGap: 1, color: 'text.secondary', fontSize: '0.875rem' }}>
                    <MuiLink
                      component={Link}
                      sx={{ display: 'flex', alignItems: 'center', gap: 1, color: 'text.primary', fontWeight: 600, '&:hover': { color: 'primary.main' } }}
                      to={appRoutes.member(topic.author.id)}
                      underline="none"
                    >
                      {/* Chi tiết chủ đề chưa trả về ảnh đại diện nên hiển thị chữ cái đầu của tên. */}
                      <UserAvatar avatarUrl={null} displayName={topic.author.displayName} />
                      {topic.author.displayName}
                    </MuiLink>
                    <span aria-hidden="true">·</span>
                    <time dateTime={topic.publishedAtUtc}>{formatDateTime(topic.publishedAtUtc)}</time>
                    <span aria-hidden="true">·</span>
                    <MuiLink
                      color="inherit"
                      component={Link}
                      sx={{ '&:hover': { color: 'primary.main' } }}
                      to={`${topic.type === 'question' ? appRoutes.questions : appRoutes.articles}?categoryId=${topic.category.id}`}
                      underline="none"
                    >{topic.category.name}</MuiLink>
                  </Stack>
                  <Stack direction="row" sx={{ mt: 1.5, flexWrap: 'wrap', alignItems: 'center', columnGap: 2, rowGap: 1, color: 'text.secondary', fontSize: '0.75rem' }}>
                    <span className="topic-stat" title={t('stats.views')}><ViewIcon />{topic.viewCount}<span className="sr-only"> {t('stats.viewsUnit')}</span></span>
                    <span title={t('detail.readingTimeTitle')}>{t('detail.readingTime', { count: Math.max(1, readingContent.readingMinutes) })}</span>
                    {wasUpdatedAfterPublication && topic.updatedAtUtc && (
                      <time dateTime={topic.updatedAtUtc}>{t('detail.updated', { time: formatDateTime(topic.updatedAtUtc) })}</time>
                    )}
                  </Stack>
                  {topic.tags.length > 0 && (
                    <Stack direction="row" sx={{ mt: 2, flexWrap: 'wrap', gap: 1 }}>
                      {topic.tags.map((tag) => (
                        <Chip
                          clickable
                          component={Link}
                          key={tag.id}
                          label={`#${tag.name}`}
                          size="small"
                          sx={topicTagChipSx}
                          to={`${appRoutes.search}?tagId=${tag.id}`}
                          variant="outlined"
                        />
                      ))}
                    </Stack>
                  )}
                </Box>

                {isOwnTopic && isAwaitingReview && (
                  <Alert severity="info" sx={{ mx: { xs: 3, sm: 4 }, mt: 3 }}>
                    {t('detail.awaitingReview')}
                  </Alert>
                )}
                {isOwnTopic && !isAwaitingReview && pendingMediaCount > 0 && (
                  <Alert severity="info" sx={{ mx: { xs: 3, sm: 4 }, mt: 3 }}>
                    {t('detail.pendingMedia', { count: pendingMediaCount })}
                  </Alert>
                )}
                <RichHtml
                  className="reading-content"
                  codeButtonLabel={isAwaitingReview ? undefined : t('assistant.explainCode')}
                  html={readingContent.html}
                  onClick={assistant.explainClickedCode}
                  sx={{
                    p: { xs: 3, sm: 4 },
                    color: 'text.primary',
                    lineHeight: 2,
                    '& a': { color: 'primary.main', textDecoration: 'underline' },
                    '& p': { mb: 2.5 },
                  }}
                />
              </article>
              {/* Bài chưa lên thì chưa ai bình chọn, lưu, chia sẻ hay trả lời được. */}
              {!isAwaitingReview && <>
              <TopicActionRail
                answerCount={answerCount}
                authorId={topic.author.id}
                discussionId={discussionId}
                isAssistantOpen={assistant.isOpen}
                key={`rail-${topic.id}`}
                onToggleAssistant={assistant.toggle}
                title={topic.title}
                topicId={topic.id}
              />
              {assistant.isOpen && <AssistantPanel assistant={assistant} />}
              <DiscussionSection
                isLocked={topic.isDiscussionLocked}
                key={topic.id}
                onTotalChange={setAnswerCount}
                sectionId={discussionId}
                topicAuthorId={topic.author.id}
                topicId={topic.id}
                topicType={topic.type}
              />
              <RecommendedTopics key={`recommended-${topic.id}`} topicId={topic.id} />
              </>}
            </div>
            {/* Cột phải trên màn rộng: tác giả, rồi mục lục và bài liên quan bám theo khi cuộn. Màn hẹp thì ẩn. */}
            <aside aria-label={t('detail.sidebar')} className="topic-reading-sidebar">
              <AuthorCard authorId={topic.author.id} authorName={topic.author.displayName} key={`author-${topic.id}`} />
              <div className="topic-reading-sidebar__sticky">
                <ReadingTableOfContents headings={readingContent.headings} key={`toc-${topic.id}`} variant="desktop" />
                <RelatedTopics key={`related-${topic.id}`} topicId={topic.id} />
              </div>
            </aside>
          </div>
        )}
      </div>
    </main>
  )
}
