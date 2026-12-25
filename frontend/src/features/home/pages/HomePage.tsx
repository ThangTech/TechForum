import Box from '@mui/material/Box'
import Button from '@mui/material/Button'
import Chip from '@mui/material/Chip'
import MenuItem from '@mui/material/MenuItem'
import Stack from '@mui/material/Stack'
import Tab from '@mui/material/Tab'
import Tabs from '@mui/material/Tabs'
import TextField from '@mui/material/TextField'
import Typography from '@mui/material/Typography'
import { useTranslation } from 'react-i18next'
import type { TopicType, TopicFeedMode } from '../../topics/types/topics'
import { useHomePage } from '../hooks/useHomePage'
import { TagPanel } from '../components/TagPanel'
import { TopicFeed } from '../../topics/components/TopicFeed'
import { BannerSlider } from '../components/BannerSlider'
import { CategoryChips } from '../components/CategoryChips'
import { ExploreNav } from '../components/ExploreNav'
import { HomeHero } from '../components/HomeHero'
import { TechNewsSection } from '../components/TechNewsSection'
import { HomeTour } from '../components/HomeTour'
import { QuestionHighlightsPanel } from '../../topics/components/QuestionHighlightsPanel'
import { RankingPreviewPanel } from '../../rankings/components/RankingPreviewPanel'
import { AuthorSuggestionsPanel } from '../../members/components/AuthorSuggestionsPanel'
import { describeFeed, feedLabel, feedTabs, parseRange, rangeLabel, topRanges } from '../utils/feedLogic'

interface HomePageProps {
  fixedType?: 'Article' | 'Question'
  title?: string
  description?: string
  sort?: 'discussion'
  showTour?: boolean
  // Shows the banner slider and the technology news above the list (only on the first page without filters).
  showHighlights?: boolean
}

export const HomePage = ({
  fixedType,
  title,
  description,
  sort,
  showTour = false,
  showHighlights = false,
}: HomePageProps) => {
  const { t } = useTranslation('home')
  const {
    currentPath,
    feed,
    range,
    categoryId,
    tagId,
    keyword,
    selectedType,
    questionStatus,
    areHighlightsShown,
    areFiltersOpen,
    setAreFiltersOpen,
    categories,
    tags,
    tagsPanel,
    categoriesPanel,
    highlights,
    topics,
    topicError,
    areTopicsLoading,
    retryTopics,
    requiresLogin,
    loginUrl,
    updateSearchParams,
    handleFilter,
  } = useHomePage({ fixedType, sort, showHighlights })

  return (
    <main className="main-area" id="main-content">
      {showTour && <HomeTour />}
      <div className="page-content">
        <HomeHero title={title ?? t('pages.fallback.title')} description={description ?? t('pages.fallback.description')} />

        <div className="content-grid">
          <aside className="browse-filters" aria-label={t('filters.label')}>
            <ExploreNav currentPath={currentPath} />
            <details open={areFiltersOpen} onToggle={(event) => setAreFiltersOpen(event.currentTarget.open)}>
              <summary>{t('filters.byTag')}</summary>
              <TagPanel tags={tags} error={tagsPanel.error}
                isLoading={tagsPanel.isLoading}
                onRetry={tagsPanel.retry}
                selectedId={tagId}
                onSelect={(id) => updateSearchParams({ tagId: id === tagId ? undefined : id, page: undefined })} />
            </details>
          </aside>
          <Box sx={{ minWidth: 0 }}>
            {areHighlightsShown && (
              <>
                <BannerSlider />
                <TechNewsSection />
              </>
            )}
            {/* The anchor of the list: footer links such as "/articles?categoryId=1#topic-list" scroll here. */}
            <Box id="topic-list" sx={{ scrollMarginTop: 'calc(16px + var(--header-height))' }} />
            <CategoryChips
              categories={categories}
              error={categoriesPanel.error}
              isLoading={categoriesPanel.isLoading}
              onRetry={categoriesPanel.retry}
              onSelect={(id) => updateSearchParams({ categoryId: id, page: undefined })}
              selectedId={categoryId}
            />
            {!sort && (
              <Tabs
                aria-label={t('filters.feed')}
                onChange={(_, value: TopicFeedMode) => updateSearchParams({ feed: value === 'latest' ? undefined : value, page: undefined })}
                sx={{ mb: 2, borderBottom: 1, borderColor: 'divider' }}
                value={feed}
                variant="fullWidth"
              >
                {feedTabs.map((value) => (
                  <Tab
                    key={value}
                    label={feedLabel(value)}
                    sx={{ color: 'text.secondary', '&.Mui-selected': { color: 'primary.main' } }}
                    value={value}
                  />
                ))}
              </Tabs>
            )}
            <Stack direction="row" sx={{ alignItems: 'center', flexWrap: 'wrap', gap: 1.5, mb: 1.5 }}>
              <Typography color="text.secondary" variant="body2">{sort === 'discussion'
                ? t('filters.discussionOrder')
                : describeFeed(feed, range)}</Typography>
              {feed === 'top' && (
                <TextField
                  fullWidth={false}
                  label={t('filters.range')}
                  onChange={(event) => updateSearchParams({ range: parseRange(event.target.value), page: undefined })}
                  select
                  size="small"
                  slotProps={{ inputLabel: { shrink: true } }}
                  sx={{ minWidth: 170 }}
                  value={range}
                >
                  {topRanges.map((value) => <MenuItem key={value} value={value}>{rangeLabel(value)}</MenuItem>)}
                </TextField>
              )}
              {!fixedType && (
                <TextField
                  fullWidth={false}
                  label={t('filters.type')}
                  onChange={(event) => updateSearchParams({ type: event.target.value, questionStatus: undefined, page: undefined })}
                  select
                  size="small"
                  slotProps={{ inputLabel: { shrink: true }, select: { displayEmpty: true } }}
                  sx={{ minWidth: 160 }}
                  value={selectedType ?? ''}
                >
                  <MenuItem value="">{t('filters.all')}</MenuItem>
                  <MenuItem value="Article">{t('filters.article')}</MenuItem>
                  <MenuItem value="Question">{t('filters.question')}</MenuItem>
                </TextField>
              )}
              {selectedType !== 'Article' && (
                <TextField
                  fullWidth={false}
                  label={t('filters.questionStatus')}
                  onChange={(event) => updateSearchParams({ questionStatus: event.target.value, page: undefined })}
                  select
                  size="small"
                  slotProps={{ inputLabel: { shrink: true }, select: { displayEmpty: true } }}
                  sx={{ minWidth: 230, maxWidth: '100%' }}
                  value={questionStatus ?? ''}
                >
                  <MenuItem value="">{t('filters.all')}</MenuItem>
                  <MenuItem value="unanswered">{t('filters.unanswered')}</MenuItem>
                  <MenuItem value="unsolved">{t('filters.unsolved')}</MenuItem>
                  <MenuItem value="solved">{t('filters.solved')}</MenuItem>
                </TextField>
              )}
            </Stack>
            {(categoryId || tagId || keyword || questionStatus) && (
              <Stack aria-label={t('filters.active')} direction="row" sx={{ alignItems: 'center', flexWrap: 'wrap', gap: 1, mb: 1.5 }}>
                {keyword && <Typography component="span" variant="body2">{t('filters.keyword', { keyword })}</Typography>}
                {categoryId && (
                  <Chip
                    clickable
                    label={t('filters.removeCategory', { name: categories.find((item) => item.id === categoryId)?.name ?? categoryId })}
                    onClick={() => updateSearchParams({ categoryId: undefined, page: undefined })}
                    onDelete={() => updateSearchParams({ categoryId: undefined, page: undefined })}
                    size="small"
                    variant="outlined"
                  />
                )}
                {tagId && (
                  <Chip
                    clickable
                    label={t('filters.removeTag', { name: tags.find((item) => item.id === tagId)?.name ?? tagId })}
                    onClick={() => updateSearchParams({ tagId: undefined, page: undefined })}
                    onDelete={() => updateSearchParams({ tagId: undefined, page: undefined })}
                    size="small"
                    variant="outlined"
                  />
                )}
                {questionStatus && (
                  <Chip
                    clickable
                    label={t('filters.removeQuestionStatus')}
                    onClick={() => updateSearchParams({ questionStatus: undefined, page: undefined })}
                    onDelete={() => updateSearchParams({ questionStatus: undefined, page: undefined })}
                    size="small"
                    variant="outlined"
                  />
                )}
                <Button
                  onClick={() => updateSearchParams({ keyword: undefined, categoryId: undefined, tagId: undefined, questionStatus: undefined, page: undefined })}
                  size="small"
                  sx={{ textDecoration: 'underline' }}
                >{t('filters.clear')}</Button>
              </Stack>
            )}
          <TopicFeed
            key={keyword}
            data={topics}
            error={topicError}
            isLoading={areTopicsLoading}
            onFilter={handleFilter}
            onPageChange={(nextPage) => updateSearchParams({ page: nextPage <= 1 ? undefined : nextPage })}
            onRetry={retryTopics}
            selectedType={selectedType?.toLowerCase() as TopicType | undefined}
            isDiscussion={sort === 'discussion'}
            feed={feed}
            requiresLogin={requiresLogin}
            loginUrl={loginUrl}
            onShowLatest={() => updateSearchParams({ feed: undefined, page: undefined })}
          />
          </Box>

          <aside className="browse-questions" aria-label={t('filters.highlights')}>
            <RankingPreviewPanel />
            <AuthorSuggestionsPanel />
            <QuestionHighlightsPanel
              data={highlights.data}
              error={highlights.error}
              isLoading={highlights.isLoading}
              onRetry={highlights.retry}
            />
          </aside>
        </div>
      </div>
    </main>
  )
}
